using UnityEngine;

public class TimeCapacitor : MonoBehaviour
{
    public float bonusTime = 10f;

    private bool collected;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collected || !collision.CompareTag("Player"))
        {
            return;
        }

        GameTimer gameTimer =
            FindFirstObjectByType<GameTimer>();

        if (gameTimer != null && gameTimer.AddTime(bonusTime))
        {
            collected = true;
            Destroy(gameObject);
        }
    }
}