using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Game_Manager : MonoBehaviour
{
    public GameObject levelCompleteUI;
    public GameObject gameOverUI;
    public GameTimer gameTimer;

    [Header("Destruction Effect")]
    public ParticleSystem destructionEffect;
    public float destructionDelay = 1.2f;

    [SerializeField] private AudioClip destructionSound;
    private bool gameHasEnded = false;

    [SerializeField] private int nextLevelIndex = -1;
 
    public void CompleteLevel()
    {
        if (gameHasEnded)
        {
            return;
        }

        gameHasEnded = true;
        StopGameplay();
        CircuitResultMenu.Open(4, nextLevelIndex, true);
    }

    public void GameOver()
    {
        if (gameHasEnded)
        {
            return;
        }

        gameHasEnded = true;
        StopGameplay();

        StartCoroutine(DestructionSequence());
    }

    private IEnumerator DestructionSequence()
    {
        PlayerLives player =
            FindFirstObjectByType<PlayerLives>();

        if (player != null)
        {
            Vector3 effectPosition = player.transform.position;

            player.PlaySFX(destructionSound);

            if (player.playerSprite != null)
            {
                effectPosition = player.playerSprite.bounds.center;
                player.playerSprite.enabled = false;
            }

            if (destructionEffect != null)
            {
                ParticleSystem effect = Instantiate(
                    destructionEffect,
                    effectPosition,
                    Quaternion.identity
                );

                effect.Play();

                yield return new WaitForSecondsRealtime(destructionDelay);
            }
        }

        CircuitResultMenu.Open(5, -1, false);
    }

    void StopGameplay()
    {
        if (gameTimer != null)
        {
            gameTimer.StopTimer();
        }

        WaypointMovement movement =
            FindFirstObjectByType<WaypointMovement>();

        if (movement != null)
        {
            movement.enabled = false;
        }

        PlayerLives playerLives =
            FindFirstObjectByType<PlayerLives>();

        if (playerLives != null)
        {
            playerLives.StopLives();
        }

        GameObject[] obstacles =
            GameObject.FindGameObjectsWithTag("Obstacle");

        foreach (GameObject obstacle in obstacles)
        {
            obstacle.SetActive(false);
        }
    }
    public void Restart()
    {
        SceneManager.LoadScene(
            SceneManager.GetActiveScene().name
        );
    }
}