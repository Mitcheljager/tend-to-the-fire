using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.InputSystem;
using Random=UnityEngine.Random;

public class Fire : Interactable {
    [Separator]
    [Header("Config")]
    public FireSmother fireSmother;
    public float maxLightRange = 20f;
    public float maxLightIntensity;
    public float maxFuel = 10f;
    public float maxEffectiveFuel = 5f;
    public float fuelConsumptionPerSecond = 1f;
    public AnimationCurve lightIntensityCurve = new(new Keyframe(0f, 1f), new Keyframe(0.75f, 1f), new Keyframe(1f, 0f));
    public AnimationCurve lightRangeCurve = new(new Keyframe(0f, 1f), new Keyframe(0.75f, 1f), new Keyframe(1f, 0f));
    public AnimationCurve totalSafetyCurve = new(new Keyframe(0f, 1f), new Keyframe(0.75f, 1f), new Keyframe(1f, 0f));
    public FireEffects fireEffects;
    public FireAudio fireAudio;
    public NavMeshObstacle navMeshObstacle;
    [Header("Fluff")]
    public string interactTextAble = "Tend to the fire";
    public string interactTextUnable = "You have nothing left";
    public Sprite interactImageAble;
    public Sprite interactImageUnable;
    [Header("State")]
    [Fade] public List<Fuel> activeFuel;
    [Fade] public float currentFuel = 0f;
    [Fade] public float currentLightIntensity = 0f;
    [Fade] public float currentLightRange = 0f;
    [Fade] public float currentMultiplier = 0f;
    [Fade] public float currentTotalSafetyRange = 0f;

    private PlayerInventory playerInventory;
    private float lastFuelRotation = 0f;

    void OnDrawGizmos() {
        Gizmos.color = Color.orange;
        Gizmos.DrawWireSphere(transform.position, currentLightRange);

        Gizmos.color = Color.blue;
        Gizmos.DrawWireSphere(transform.position, currentTotalSafetyRange);
    }

    void Start() {
        playerInventory = FindFirstObjectByType<PlayerInventory>();
    }

    public override void Update() {
        base.Update();

        DecreaseActiveFuel();
        SetCurrentFuel();
        SetFireSize();

        #if UNITY_EDITOR
            if (new Controls().keyboard.f1Key.wasPressedThisFrame) AddEditorFuel(5);
        #endif
    }

    public void LateUpdate() {
        SetNavMeshObstacle();
    }

    public override void Interact() {
        AddFuelFromPlayerInventory();
    }

    public override string GetInteractText() {
        return playerInventory.IsCarryingAnyFuel() ? interactTextAble : interactTextUnable;
    }

    public override Sprite GetInteractImage() {
        return playerInventory.IsCarryingAnyFuel() ? interactImageAble : interactImageUnable;
    }

    private void SetCurrentFuel() {
        float total = 0f;

        foreach (Fuel fuel in activeFuel) {
            total += fuel.currentFuel;
        }

        currentFuel = total;
    }

    private void SetFireSize() {
        float fuelMultiplier = 1f / Mathf.Min(maxFuel, maxEffectiveFuel) * Mathf.Min(currentFuel, maxEffectiveFuel);
        float smotherMultiplier = 1f - fireSmother.currentSmother;

        currentMultiplier = fuelMultiplier * smotherMultiplier;

        currentLightRange = maxLightRange * lightRangeCurve.Evaluate(currentMultiplier);
        currentLightIntensity = maxLightIntensity * lightIntensityCurve.Evaluate(currentMultiplier);
        currentTotalSafetyRange = maxLightRange * totalSafetyCurve.Evaluate(currentMultiplier);
    }

    private void SetNavMeshObstacle() {
        navMeshObstacle.radius = currentTotalSafetyRange;
    }

    private void DecreaseActiveFuel() {
        foreach (Fuel fuel in activeFuel) {
            fuel.DecreaseCurrentFuel(Time.deltaTime * fuelConsumptionPerSecond / activeFuel.Count);
        }

        activeFuel = activeFuel.Where(fuel => fuel.currentFuel > 0).ToList();
    }

    private void ApplyRandomRotationToFuel(Fuel fuel) {
        float randomRotation = Random.Range(0, 360f);

        if (Mathf.Abs(randomRotation - lastFuelRotation) < 30f) randomRotation += 30f;

        lastFuelRotation = randomRotation;

        fuel.transform.rotation = Quaternion.Euler(0f, randomRotation, 0f);
    }

    private void AddFuelFromPlayerInventory() {
        if (!playerInventory.IsCarryingAnyFuel()) return;

        Fuel fuel = playerInventory.carryingFuel[0];

        ApplyRandomRotationToFuel(fuel);

        StartCoroutine(AnimateFuelToFire(fuel));

        playerInventory.UseFuel(fuel, this, false);
    }

    public void AddEditorFuel(float amount, float smotherIncrease = 0.1f) {
        GameObject fuelObject = new("Editor created fuel");
        fuelObject.AddComponent<Fuel>();

        Fuel fuel = fuelObject.GetComponent<Fuel>();
        fuel.maxFuel = amount;
        fuel.smotherIncrease = smotherIncrease;

        activeFuel.Add(fuel);
        fireSmother.AddSmother(fuel);
    }

    public void AddFuelFromPrefab(GameObject fuelPrefab) {
        GameObject fuelObject = GameObject.Instantiate(fuelPrefab, transform.position, Quaternion.identity);
        fuelObject.name = "Prefab created fuel";
        fuelObject.transform.parent = transform;
        fuelObject.transform.rotation = Quaternion.Euler(0, Random.Range(0, 360f), 0);

        Fuel fuel = fuelObject.GetComponent<Fuel>();
        fuel.currentFuel = fuel.maxFuel;

        activeFuel.Add(fuel);
    }

    private IEnumerator AnimateFuelToFire(Fuel fuel) {
        Vector3 startPosition = fuel.transform.position;
        Quaternion startRotation = fuel.transform.rotation;

        GameObject meshGameObject = fuel.meshGameObject;
        GameObject clonedObject = Instantiate(meshGameObject);

        clonedObject.transform.position = startPosition;
        clonedObject.transform.rotation = startRotation;

        fuel.SetMeshesActive(false);
        clonedObject.SetActive(true);

        while(Vector3.Distance(transform.position, clonedObject.transform.position) > 0.01f) {
            clonedObject.transform.position = Vector3.MoveTowards(clonedObject.transform.position, transform.position, fuel.distancePerSecond * Time.deltaTime);

            yield return null;
        }

        Destroy(clonedObject);
        fuel.meshGameObject.SetActive(true);

        fireEffects.BurstEmbers(Mathf.Min((activeFuel.Count - 1) * Mathf.CeilToInt(fuel.maxFuel / 10), 5));
        fireSmother.AddSmother(fuel);
        fireAudio.audioHelperWoosh.PlayRandomClip();
    }
}
