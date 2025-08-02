using UnityEngine;

public class FloorDisappears : MonoBehaviour
{
    public int requiredCollectables = 5;
    public GameObject floorObject;

    private int currentCollectables = 0;

    // This function should be called when a collectable is picked up
    public void AddCollectable()
    {
        currentCollectables++;

        if (currentCollectables >= requiredCollectables)
        {
            if (floorObject != null)
            {
                floorObject.SetActive(false); // Makes the floor disappear
            }
        }
    }
}
