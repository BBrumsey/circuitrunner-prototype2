using TMPro;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;

public class Menu_Manager : MonoBehaviour
{
    public static Menu_Manager Instance;

    [SerializeField] private TMP_Text volumeLabel;
    public bool isMuted;
    public float selectedVolume = 1;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        if (Instance != null)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    public void LoadScene(int sceneIndex)
    {
        SceneManager.LoadScene(sceneIndex);
    }

    // Update is called once per frame
    void Update()
    {

    }

    public void ToggleMute(bool mute)
    {
        isMuted = mute;
        AudioListener.volume = mute ? 0 : selectedVolume;


    }

    public void SetVolume(float desiredVolume)
    {
        selectedVolume = Mathf.Clamp01(desiredVolume);

        AudioListener.volume = isMuted ? 0f: selectedVolume;

        if (volumeLabel != null)
        {
            volumeLabel.text = $"Volume: {selectedVolume * 100f:F0}%";
        }
    }
}
