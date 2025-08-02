using UnityEngine;

public class AppearAfterDelay : MonoBehaviour
{
    public float delay = 15f;

    private void Start()
    {
        gameObject.SetActive(false); // Hide the object at start
        Invoke(nameof(ShowObject), delay);
    }

    private void ShowObject()
    {
        gameObject.SetActive(true);
    }
}
