using UnityEngine;

public class DataChip : MonoBehaviour
{
    [SerializeField] private AudioClip pickupSound;

    private bool collected;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collected)
        {
            return;
        }

        DataCollector collector =
            collision.GetComponentInParent<DataCollector>();

        PlayerLives playerLives =
            collision.GetComponentInParent<PlayerLives>();

        if (collector != null)
        {
            collected = true;
            collector.AddData();

            if (playerLives != null)
            {
                playerLives.PlaySFX(pickupSound);
            }

            Destroy(gameObject);
        }
    }
}