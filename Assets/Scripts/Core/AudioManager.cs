using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }

    [Header("Sources")]
    public AudioSource cityAmbience; // Звук улицы
    public AudioSource engineAudio;  // Звук мотора

    private void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
    }

    public void StartGameAudio()
    {
        if (cityAmbience != null) cityAmbience.Play();
        if (engineAudio != null) engineAudio.Play();
    }

    public void StopCity()
    {
        if (cityAmbience != null) cityAmbience.Stop();
    }

    public void StopEngine()
    {
        if (engineAudio != null) engineAudio.Stop();
    }
}