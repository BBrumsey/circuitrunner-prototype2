using UnityEngine;
using UnityEngine.SceneManagement;

public class CircuitResultMenu : MonoBehaviour
{
    [SerializeField] private int titleSceneIndex;
    [SerializeField] private GameObject nextLevelButton;
    [SerializeField] private GameObject demoCompleteText;

    private static int replaySceneIndex = -1;
    private static int nextSceneIndex = -1;
    private static bool levelCleared;

    public static void Open(int resultSceneIndex, int nextLevelIndex, bool won)
    {
        replaySceneIndex = SceneManager.GetActiveScene().buildIndex;
        nextSceneIndex = nextLevelIndex;
        levelCleared = won;

        Time.timeScale = 1f;
        SceneManager.LoadScene(resultSceneIndex);
    }

    private void Start()
    {
        if (nextLevelButton != null)
        {
            nextLevelButton.SetActive(levelCleared && nextSceneIndex >= 0);
        }

        if (demoCompleteText != null)
        {
            demoCompleteText.SetActive(levelCleared && nextSceneIndex < 0);
        }
    }

    public void ReplayLevel()
    {
        if (replaySceneIndex >= 0)
        {
            SceneManager.LoadScene(replaySceneIndex);
        }
    }

    public void NextLevel()
    {
        if (levelCleared && nextSceneIndex >= 0)
        {
            SceneManager.LoadScene(nextSceneIndex);
        }
    }

    public void ReturnToTitle()
    {
        SceneManager.LoadScene(titleSceneIndex);
    }
}