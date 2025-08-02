using UnityEngine;

public class PickupItem : MonoBehaviour
{
    public FloorDisappears floorManager; // Drag the object with FloorDisappears script into this field

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            if (floorManager != null)
            {
                floorManager.AddCollectable();
            }

            Destroy(gameObject); // Remove the pickup
        }
    }
}
