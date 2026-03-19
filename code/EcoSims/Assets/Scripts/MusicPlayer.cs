using UnityEngine;
using UnityEngine.SceneManagement;

[RequireComponent(typeof(AudioSource))]
/// Plays background music
public class MusicPlayer : MonoBehaviour
{
    /// Sole instance of MusicPlayer
    public static MusicPlayer Instance { get; private set; }

    [Header("Audio Clips")]
    /// The music playing in main menu
    public AudioClip mainMenuMusic;
    /// The music playing in the simulation
    public AudioClip simulationSceneMusic;

    private AudioSource audioSource;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);

        audioSource = GetComponent<AudioSource>();
        SceneManager.sceneLoaded += OnSceneLoaded;
        
        if (audioSource.clip == null)
        {
            audioSource.clip = mainMenuMusic;
            audioSource.loop = true;
            audioSource.Play();
        }
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (scene.name == "SimulationScene")
        {
            if (audioSource.clip != simulationSceneMusic)
            {
                audioSource.clip = simulationSceneMusic;
                audioSource.loop = true;
                audioSource.Play();
            }
        }
        else
        {
            if (audioSource.clip != mainMenuMusic)
            {
                audioSource.clip = mainMenuMusic;
                audioSource.loop = true;
                audioSource.Play();
            }
        }
    }

    /// Sets the volume of audioSource
    /// Parameters:
    /// value - The volume you want to set the audioSource to
    public void SetVolume(float value)
    {
        if (audioSource != null)
            audioSource.volume = value;
    }

    private void OnDestroy()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }
}
