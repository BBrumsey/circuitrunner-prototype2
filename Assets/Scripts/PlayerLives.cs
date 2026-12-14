using System.Collections;
using TMPro;
using UnityEngine;

public class PlayerLives : MonoBehaviour
{
    public TMP_Text livesText;
    public int lives = 3;
    public int maxLives = 3;

    [Header("Damage Feedback")]
    public SpriteRenderer playerSprite;
    public Color damageColor = Color.red;
    public float flashDuration = 0.15f;
    public int flashCount = 3;

    [Header("Damage Audio")]
    [SerializeField] private AudioSource sfxSource;
    [SerializeField] private AudioClip damageSound;

    private Coroutine damageRoutine;
    private Color originalColor;
    private WaypointMovement movement;
    private bool gameEnded;

    void Start()
    {
        movement = GetComponent<WaypointMovement>();

        if (playerSprite != null)
        {
            originalColor = playerSprite.color;
        }

        UpdateLivesText();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (!gameEnded && collision.CompareTag("Obstacle"))
        {
            LoseLife();
        }
    }

    public void LoseLife()
    {
        if (gameEnded)
        {
            return;
        }

        lives = Mathf.Max(0, lives - 1);
        UpdateLivesText();

        if (sfxSource != null && damageSound != null)
        {
            sfxSource.PlayOneShot(damageSound);
        }

        // Game Over
        if (lives == 0)
        {
            gameEnded = true;

            Game_Manager gameManager =
                FindFirstObjectByType<Game_Manager>();

            if (gameManager != null)
            {
                gameManager.GameOver();
            }

            return;
        }

        // Reset player position
        if (movement != null)
        {
            movement.RespawnAtCheckpoint();
        }

        // Play damage feedback
        if (playerSprite != null)
        {
            if (damageRoutine != null)
            {
                StopCoroutine(damageRoutine);
            }

            damageRoutine = StartCoroutine(DamageFlash());
        }
    }

    public void PlaySFX(AudioClip clip)
    {
        if (sfxSource != null && clip != null)
        {
            sfxSource.PlayOneShot(clip);
        }
    }
    private IEnumerator DamageFlash()
    {
        for (int i = 0; i < flashCount; i++)
        {
            playerSprite.color = damageColor;

            yield return new WaitForSeconds(flashDuration);

            playerSprite.color = originalColor;

            yield return new WaitForSeconds(flashDuration);
        }

        damageRoutine = null;
    }

    public bool AddLife()
    {
        if (gameEnded || lives >= maxLives)
        {
            return false;
        }

        lives++;
        UpdateLivesText();

        return true;
    }

    public void StopLives()
    {
        gameEnded = true;
    }

    void UpdateLivesText()
    {
        if (livesText != null)
        {
            livesText.text = "Lives: " + lives;
        }
    }
}