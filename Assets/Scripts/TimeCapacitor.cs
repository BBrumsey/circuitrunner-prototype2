using UnityEngine;

public class TimeCapacitor : MonoBehaviour
{
    public float bonusTime = 10f;

    [SerializeField] private AudioClip pickupSound;

    private bool collected;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collected || !collision.CompareTag("Player"))
        {
            return;
        }

        GameTimer gameTimer =
            FindFirstObjectByType<GameTimer>();

        PlayerLives playerLives =
            collision.GetComponentInParent<PlayerLives>();

        if (gameTimer != null && gameTimer.AddTime(bonusTime))
        {
            collected = true;

            if (playerLives != null)
            {
                playerLives.PlaySFX(pickupSound);
            }

            Destroy(gameObject);
        }
    }
}