using UnityEngine;

public class EnergyBolt : MonoBehaviour
{
    [SerializeField] private AudioClip pickupSound;

    private bool collected;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collected || !collision.CompareTag("Player"))
        {
            return;
        }

        PlayerLives playerLives =
            collision.GetComponentInParent<PlayerLives>();

        if (playerLives != null && playerLives.AddLife())
        {
            collected = true;

            playerLives.PlaySFX(pickupSound);

            Destroy(gameObject);
        }
    }
}