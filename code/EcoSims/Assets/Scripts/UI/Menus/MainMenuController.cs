using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

/// Controls the UI in the main menu
public class MainMenuController : MonoBehaviour
{
    [Header("UI References")]
    /// Button that leads to the first starting option screen
    public Button startButton;
    /// Button that closes the game
    public Button exitButton;
    [Header("Audio")]
    /// Controls the volume of the game
    public Slider volumeSlider;

    private void Awake()
    {
        startButton.onClick.AddListener(OnStart);
        exitButton.onClick.AddListener(OnExit);
        if (volumeSlider != null)
        {
            volumeSlider.value = 1f;
            
            volumeSlider.onValueChanged.AddListener(OnVolumeChanged);
            
            OnVolumeChanged(volumeSlider.value);
        }
    }

    private void OnStart()
    {
        SceneManager.LoadScene("PregameSpeciesScene");
    }

    
    private void OnVolumeChanged(float value)
    {
        if (MusicPlayer.Instance != null)
            MusicPlayer.Instance.SetVolume(value);
    }
   
    private void OnExit()
    {
        Application.Quit();
    }
}