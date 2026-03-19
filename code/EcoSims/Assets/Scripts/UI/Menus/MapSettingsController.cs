// Assets/Scripts/UI/MapSettingsController.cs
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;  // Für TMP_Text

/// Controls the UI of the MapSettings scene
public class MapSettingsController : MonoBehaviour
{
    [Header("Map Size Toggles")]
    /// Toggle that sets map to small
    public Toggle toggleSmall;
    /// Toggle that sets map to large
    public Toggle toggleLarge;

    [Header("Grass & Noise Sliders")]
    /// Slider to control grass regrowth
    public Slider grassRegrowSlider;
    /// Text field that displays how fast grass regrows
    public TMP_Text grassRegrowValue;
    /// Slider that adjusts Perlin noise
    public Slider noiseScaleSlider;
    /// Text field that displays Perlin noise value
    public TMP_Text noiseScaleValue;
    /// Slider that adjusts the amount of water generated during map generation
    public Slider waterThreshSlider;
    /// Text that displays how much water the map will consist of after map generation
    public TMP_Text waterThreshValue;
    /// Slider that adjusts the amount of dirt generated during map generation
    public Slider dirtThreshSlider;
    /// Text that displays how much dirt the map will consist of after map generation
    public TMP_Text dirtThreshValue;

    [Header("Edge Water Margin")]
    /// Slider that adjusts the amount of tiles of water on the edge of the map
    public Slider edgeMarginSlider;
    /// Text that displays the amount of water tiles on the edge of the map
    public TMP_Text edgeMarginValue;

    [Header("Navigation Buttons")]
    /// Button that leads back to the previous scene
    public Button backButton;
    /// Button that leads to the next scene
    public Button nextButton;

    private void Start()
    {
        var gs = GameSettings.Instance;
        
        toggleSmall.isOn  = gs.mapSize == GameSettings.MapSize.Small;
        toggleLarge.isOn  = gs.mapSize == GameSettings.MapSize.Large;
        
        grassRegrowSlider.value = gs.grassRegrowTime;
        noiseScaleSlider.value  = gs.noiseScale;
        waterThreshSlider.value = gs.waterThreshold;
        dirtThreshSlider.value  = gs.dirtThreshold;
        grassRegrowSlider.onValueChanged.AddListener((_) => OnGrassRegrowChanged());
        noiseScaleSlider.onValueChanged.AddListener((_) => OnNoiseScaleChanged());
        waterThreshSlider.onValueChanged.AddListener((_) => OnWaterThreshChanged());
        dirtThreshSlider.onValueChanged.AddListener((_) => OnDirtThreshChanged());
        edgeMarginSlider.onValueChanged.AddListener((_) => OnEdgeMarginChanged());
        
        edgeMarginSlider.value = gs.edgeWaterMargin;
        
        backButton.onClick.AddListener(OnBackPressed);
        nextButton.onClick.AddListener(OnNextPressed);

        UpdateAllValueTexts();
    }

    private void UpdateAllValueTexts()
    {
        grassRegrowValue.text    = $"{grassRegrowSlider.value:0} s";
        noiseScaleValue.text     = $"{noiseScaleSlider.value:0.00}";
        waterThreshValue.text    = $"{waterThreshSlider.value:0.00}";
        dirtThreshValue.text     = $"{dirtThreshSlider.value:0.00}";
        edgeMarginValue.text     = $"{edgeMarginSlider.value:0} tiles";
    }

    /// Changes the text on grassRegrowValue to current value
    public void OnGrassRegrowChanged()    => grassRegrowValue.text    = $"{grassRegrowSlider.value:0} s";
    /// Changes the text on noiseScaleValue to current value
    public void OnNoiseScaleChanged()     => noiseScaleValue.text     = $"{noiseScaleSlider.value:0.00}";
    /// Changes the text on waterThreshValue to current value
    public void OnWaterThreshChanged()    => waterThreshValue.text    = $"{waterThreshSlider.value:0.00}";
    /// Changes the text on dirtThreshValue to current value
    public void OnDirtThreshChanged()     => dirtThreshValue.text     = $"{dirtThreshSlider.value:0.00}";
    /// Changes the text on edgeMarginValue to current value
    public void OnEdgeMarginChanged()     => edgeMarginValue.text     = $"{edgeMarginSlider.value:0} tiles";

    /// Loads previous scene when Back button is pressed
    public void OnBackPressed()
    {
        SceneManager.LoadScene("SettlementSettingsScene");
    }

    /// Loads next scene when Next button is pressed
    public void OnNextPressed()
{
    var gs = GameSettings.Instance;
    
    if (toggleSmall.isOn)       gs.mapSize = GameSettings.MapSize.Small;
    else                         gs.mapSize = GameSettings.MapSize.Large;
    
    gs.grassRegrowTime = grassRegrowSlider.value;
    gs.noiseScale      = noiseScaleSlider.value;
    gs.waterThreshold  = waterThreshSlider.value;
    gs.dirtThreshold   = dirtThreshSlider.value;
    gs.edgeWaterMargin = Mathf.RoundToInt(edgeMarginSlider.value);
    
    SimulationManager.Instance.SetSpeciesConfigs(gs.speciesConfigs);
    
    SceneManager.LoadScene("SimulationScene");
}
}
