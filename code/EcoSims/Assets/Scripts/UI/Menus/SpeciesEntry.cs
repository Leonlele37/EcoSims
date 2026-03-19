// Assets/Scripts/UI/SpeciesEntry.cs
using System;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

/// Controls the UI of the Species Entry scene
public class SpeciesEntry : MonoBehaviour
{
    [Header("Fields")]
    /// InputField for species name
    public TMP_InputField nameField;
    /// InputField for species speed
    public TMP_InputField speedField;
    /// InputField for species hunger rate
    public TMP_InputField hungerRateField;
    /// InputField for species reproduction cooldown
    public TMP_InputField reproductionCooldownField;
    /// InputField for species vision range
    public TMP_InputField visionRangeField;
    /// Toggle if species is a predator
    public Toggle predatorToggle;
    /// Button to remove species
    public Button removeButton;
    /// InputField for danger value
    public TMP_InputField dangerField;

    /// The toggles for animal icons
    public Toggle[] iconToggles;
    private Sprite[] availableIcons;

    

    private SpeciesConfig config;
    private Action<SpeciesConfig, GameObject> onRemove;
    

    /// Loads the standard parameters for animal species into the input fields and adds listeners to acquire changes
    public void Initialize(SpeciesConfig cfg, Action<SpeciesConfig, GameObject> onRemove)
    {
        this.config   = cfg;
        this.onRemove = onRemove;

        
        nameField.text                 = cfg.speciesName;
        speedField.text                = cfg.speed.ToString();
        hungerRateField.text           = cfg.hungerRate.ToString();
        reproductionCooldownField.text = cfg.reproductionCooldown.ToString();
        visionRangeField.text          = cfg.visionRange.ToString();
        predatorToggle.isOn            = cfg.isPredator;
        dangerField.text = cfg.danger.ToString();

        nameField.onEndEdit.AddListener(v => cfg.speciesName = v);
        speedField.onEndEdit.AddListener(v => float.TryParse(v, out cfg.speed));
        hungerRateField.onEndEdit.AddListener(v => float.TryParse(v, out cfg.hungerRate));
        reproductionCooldownField.onEndEdit.AddListener(v => float.TryParse(v, out cfg.reproductionCooldown));
        visionRangeField.onEndEdit.AddListener(v => float.TryParse(v, out cfg.visionRange));
        predatorToggle.onValueChanged.AddListener(v => cfg.isPredator = v);
        dangerField.onEndEdit.AddListener(v => float.TryParse(v, out cfg.danger));
        
        availableIcons = LoadFirstSpritesFromSheets();

        
        for (int i = 0; i < iconToggles.Length; i++)
        {
            int idx = i; 
            iconToggles[i].onValueChanged.AddListener(isOn =>
            {
                if (isOn)
                {
                    for (int j = 0; j < iconToggles.Length; j++)
                        if (j != idx)
                            iconToggles[j].isOn = false;
                    if (availableIcons != null && idx < availableIcons.Length)
                        cfg.iconName = availableIcons[idx].name;
                }
            });
        }

        int initialIndex = 0;
        if (!string.IsNullOrEmpty(cfg.iconName))
        {
            initialIndex = Array.FindIndex(availableIcons, s => s.name == cfg.iconName);
            if (initialIndex < 0) initialIndex = 0;
        }
        iconToggles[initialIndex].isOn = true;
        cfg.iconName = availableIcons[initialIndex].name;

        
        removeButton.onClick.AddListener(() => onRemove(cfg, gameObject));
    }
    private Sprite[] LoadFirstSpritesFromSheets()
    {
        var allSprites = Resources.LoadAll<Sprite>("AnimalIcons");
        return allSprites.Where(s => s.name.EndsWith("_0")).OrderBy(s => s.name).ToArray();
    }
}

