using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;



/// Controls the UI of the PreGameSpecies scene

public class PreGameSpeciesUI : MonoBehaviour
{
    [Header("UI References")]
    /// Parent of this GameObject
    public Transform contentParent;
    /// Prefab of the SpeciesEntry
    public GameObject speciesEntryPrefab;
    /// Button that adds a new species entry field
    public Button addSpeciesButton;
    /// Button that leads to the previous scene
    public Button backButton;
    /// Button that leads to the next scene
    public Button nextButton;
    // Button that adds two default species
    public Button addDefaultSpeciesButton;

    private List<SpeciesConfig> speciesConfigs = new List<SpeciesConfig>();
    private const int MAX_SPECIES = 4; 
    private Sprite[] availableIcons;

    void Awake()
    {
        speciesConfigs.AddRange(Resources.LoadAll<SpeciesConfig>("SpeciesConfigs"));

        foreach (var cfg in speciesConfigs)
            CreateEntry(cfg);

        addSpeciesButton.onClick.AddListener(OnAddSpecies);
        backButton.onClick.AddListener(OnBack);
        nextButton.onClick.AddListener(OnNext);
        addDefaultSpeciesButton.onClick.AddListener(AddDefaultSpecies);
        availableIcons = Resources.LoadAll<Sprite>("AnimalIcons")
            .Where(s => s.name.EndsWith("_0"))
            .OrderBy(s => s.name)
            .ToArray();

        UpdateAddSpeciesButton(); 
    }

    void CreateEntry(SpeciesConfig cfg)
    {
        if (speciesEntryPrefab == null || contentParent == null)
            return;

        var go = Instantiate(speciesEntryPrefab, contentParent);
        var entry = go.GetComponent<SpeciesEntry>();
        if (entry != null)
            entry.Initialize(cfg, OnRemoveEntry);
    }

    void OnAddSpecies()
    {
        if (speciesConfigs.Count >= MAX_SPECIES) 
            return;

        var cfg = ScriptableObject.CreateInstance<SpeciesConfig>();
        cfg.speciesName = "New Species";
        speciesConfigs.Add(cfg);
        CreateEntry(cfg);

        UpdateAddSpeciesButton();
    }

    void OnRemoveEntry(SpeciesConfig cfg, GameObject entryGO)
    {
        speciesConfigs.Remove(cfg);
        Destroy(entryGO);

        UpdateAddSpeciesButton(); 
    }

    void UpdateAddSpeciesButton()
    {
        addSpeciesButton.interactable = speciesConfigs.Count < MAX_SPECIES;
    }

    void OnBack()
    {
        SceneManager.LoadScene("MainMenuScene");
    }

    void OnNext()
    {
        GameSettings.Instance.speciesConfigs = new List<SpeciesConfig>(speciesConfigs);
        SceneManager.LoadScene("SettlementSettingsScene");
    }
    void AddDefaultSpecies()
    {
        if (speciesConfigs.Count + 2 > MAX_SPECIES) return; // Sicherheit

        // Species 1: Beispiel "wolf"
        var wolf = ScriptableObject.CreateInstance<SpeciesConfig>();
        wolf.speciesName = "Wolf";
        wolf.speed = 3f;
        wolf.hungerRate = 0.1f;
        wolf.visionRange = 25f;
        wolf.reproductionCooldown = 60f;
        wolf.isPredator = true;
        wolf.danger = 40f;
        wolf.iconName = availableIcons[7].name; // Oder wie dein Icon heißt!

        speciesConfigs.Add(wolf);
        CreateEntry(wolf);

        // Species 2: Beispiel "Bunny"
        var bunny = ScriptableObject.CreateInstance<SpeciesConfig>();
        bunny.speciesName = "Bunny";
        bunny.speed = 2.5f;
        bunny.hungerRate = 0.1f;
        bunny.visionRange = 25f;
        bunny.reproductionCooldown = 10f;
        bunny.isPredator = false;
        bunny.danger = 0f;
        bunny.iconName = availableIcons[3].name; // Oder wie dein Icon heißt!

        speciesConfigs.Add(bunny);
        CreateEntry(bunny);

        UpdateAddSpeciesButton();
    }
}
