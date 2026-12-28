using UnityEngine;
using System.Collections;

public class Fuel : Interactable {
    [Separator]
    public float maxFuel = 10f;
    public float smotherIncrease = 0.5f;
    public float weight = 0f;
    public Renderer[] materialRenderers;
    [Header("Animation")]
    public GameObject meshGameObject;
    public float distancePerSecond = 1f;
    [Header("State")]
    [Fade] public float currentFuel = 0;
    [Fade] [Range(0f, 1f)] public float currentFuelNormalized = 1f;

    private PlayerInventory playerInventory;

    void OnDrawGizmos() {
        if (this.enabled) Gizmos.DrawIcon(transform.position, "fuel.png", false, Color.orangeRed);
    }

    void Start() {
        playerInventory = FindAnyObjectByType<PlayerInventory>();

        currentFuel = maxFuel;
    }

    public override void Interact() {
        Debug.Log("Pick up");

        StartCoroutine(AnimateToInventory());

        playerInventory.PickUpFuel(this);
    }

    public void DecreaseCurrentFuel(float amount) {
        currentFuel -= amount;
        currentFuelNormalized = 1 / maxFuel * currentFuel;

        if (currentFuel <= 0) DestroyFuel();

        SetMaterial();
    }

    public void DestroyFuel() {
        Destroy(gameObject);
    }

    public void SetMeshesActive(bool state) {
        foreach(GameObject mesh in meshes) mesh.SetActive(state);
    }

    private void SetMaterial() {
        float multiplier = 1f / maxFuel * currentFuel;

        if (materialRenderers == null) return;

        foreach (Renderer renderer in materialRenderers) {
            renderer.material.SetFloat("_Current_Value", 1f - multiplier);
        }
    }

    private IEnumerator AnimateToInventory() {
        Vector3 startPosition = transform.position;
        Quaternion startRotation = transform.rotation;

        GameObject clonedObject = Instantiate(meshGameObject);

        clonedObject.transform.position = startPosition;
        clonedObject.transform.rotation = startRotation;

        clonedObject.SetActive(true);

        while(Vector3.Distance(clonedObject.transform.position, playerInventory.transform.position) > 0.01f) {
            clonedObject.transform.position = Vector3.MoveTowards(clonedObject.transform.position, playerInventory.transform.position, distancePerSecond * Time.deltaTime);

            yield return null;
        }

        Destroy(clonedObject);
    }
}
