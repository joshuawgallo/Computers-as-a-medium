using UnityEngine;

public class HealthPack : MonoBehaviour
{
    public int healAmount = 10;
    private PlayerHealth playerHealth;

    private void Start()
    {
        // Find the Player in the scene at runtime using its Tag
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null)
        {
            playerHealth = player.GetComponent<PlayerHealth>();
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        // Check if the object touching the health pack is the Player
        if (other.CompareTag("Player") && playerHealth != null)
        {
            // Try to heal the player
            bool wasHealed = playerHealth.Heal(healAmount);

            // Only destroy the pack if the player wasn't already at 100 health
            if (wasHealed)
            {
                Debug.Log("Health pack collected! Destroying object.");
                Destroy(gameObject);
            }
            else
            {
                Debug.Log("Player touched the pack but is already at 100 health. Pack remains.");
            }
        }
    }
}
