using UnityEngine;

public class PickupSound : MonoBehaviour
{
    public AudioClip soundToPlay;

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            // Play the pickup sound from the global AudioManager
            AudioManager.Instance.PlaySFX(soundToPlay);

            // Destroy or deactivate this pickup
            gameObject.SetActive(false);
        }
    }
}
