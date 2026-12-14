using UnityEngine;
using TMPro;

public class GameTimer : MonoBehaviour
{
    public TMP_Text timerText;
    public float startingTime = 60f;

    private float remainingTime;
    private bool timerRunning = true;

    void Start()
    {
        remainingTime = startingTime;
        UpdateTimerText();
    }

    void Update()
    {
        if (!timerRunning)
        {
            return;
        }

        remainingTime -= Time.deltaTime;
        remainingTime = Mathf.Max(0, remainingTime);

        UpdateTimerText();

        if (remainingTime <= 0)
        {
            timerRunning = false;

            Game_Manager gameManager =
                FindFirstObjectByType<Game_Manager>();

            if (gameManager != null)
            {
                gameManager.GameOver();
            }
        }
    }

    public bool AddTime(float amount)
    {
        if (!timerRunning)
        {
            return false;
        }

        remainingTime += amount;
        UpdateTimerText();

        return true;
    }

    public void StopTimer()
    {
        timerRunning = false;
    }

    void UpdateTimerText()
    {
        int totalSeconds = Mathf.CeilToInt(remainingTime);
        int minutes = totalSeconds / 60;
        int seconds = totalSeconds % 60;

        if (timerText != null)
        {
            timerText.text =
                minutes + ":" + seconds.ToString("00");
        }
    }
}