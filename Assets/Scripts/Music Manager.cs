using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class MusicManager : MonoBehaviour
{
    private void Start()
    {
        AudioSource musicSource = GetComponent<AudioSource>();
        musicSource.Play();
    }
}