using UnityEngine;

public class Checkpoint : MonoBehaviour
{
    public int waypointIndex;

    [SerializeField] private AudioClip activationSound;

    private bool activated = false;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (activated || !collision.CompareTag("Player"))
        {
            return;
        }

        WaypointMovement movement =
            collision.GetComponent<WaypointMovement>();

        PlayerLives playerLives =
            collision.GetComponentInParent<PlayerLives>();

        if (movement != null &&
            waypointIndex >= 0 &&
            waypointIndex < movement.waypoints.Length)
        {
            movement.SetCheckpoint(waypointIndex);
            activated = true;

            if (playerLives != null)
            {
                playerLives.PlaySFX(activationSound);
            }
        }
    }
}