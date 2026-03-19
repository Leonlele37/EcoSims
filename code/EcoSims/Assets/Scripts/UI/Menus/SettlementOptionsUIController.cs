using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;


/// Controls the UI in the Settlement Settings scene
public class SettlementOptionsController : MonoBehaviour
{
    private VisualElement ui;
    [SerializeField]
    private string previousScene = "PregameSpeciesScene";
    private string nextScene = "MapSettingsScene";
    [SerializeField]
    private SettlementConfig settlementConfig;
    [SerializeField]
    private SettlerConfig settlerConfig;

    private SliderInt startingFood;
    private SliderInt startingBuildingMaterial;
    private SliderInt startingHuts;
    private SliderInt startingSettlers;

    private SliderInt inhabitantsMax;
    private SliderInt requiredMaterial;

    private Slider maxHunger;
    private Slider hungerRate;
    private Slider reproductionCooldown;
    private Slider hungerThreshold;
    private Slider movementSpeed;

    private Button backButton;
    private Button confirmButton;

    private void Awake()
    {
        ui = GetComponent<UIDocument>().rootVisualElement;
    }
    private void OnEnable()
    {
        startingFood = ui.Q<SliderInt>("StartingFood");
        startingBuildingMaterial = ui.Q<SliderInt>("StartingBuildingMaterial");
        startingHuts = ui.Q<SliderInt>("StartingHuts");
        startingSettlers = ui.Q<SliderInt>("StartingSettlers");

        inhabitantsMax = ui.Q<SliderInt>("InhabitantsMax");
        requiredMaterial = ui.Q<SliderInt>("RequiredMaterial");

        maxHunger = ui.Q<Slider>("MaxHunger");
        hungerRate = ui.Q<Slider>("HungerRate");
        reproductionCooldown = ui.Q<Slider>("ReproductionCooldown");
        hungerThreshold = ui.Q<Slider>("HungerThreshold");
        movementSpeed = ui.Q<Slider>("Speed");

        backButton = ui.Q<Button>("BackButton");
        backButton.clicked += OnBackButtonClicked;
        confirmButton = ui.Q<Button>("ConfirmButton");
        confirmButton.clicked += OnConfirmButtonClicked;

        //setting sliders to default values
        //Settlement values
        startingFood.value = settlementConfig.startingFood;
        startingBuildingMaterial.value = settlementConfig.startingBuildingMaterial;
        startingHuts.value = settlementConfig.startingHuts;
        startingSettlers.value = settlementConfig.startingSettlers;
        //Hut values
        inhabitantsMax.value = settlementConfig.hutInhabitantsMax;
        requiredMaterial.value = settlementConfig.requiredMaterial;
        //Settler values
        maxHunger.value = settlerConfig.maxHunger;
        hungerRate.value = settlerConfig.hungerRate;
        reproductionCooldown.value = settlerConfig.reproductionCooldown;
        hungerThreshold.value = settlerConfig.hungerThreshold;
        movementSpeed.value = settlerConfig.movementSpeed;
    }

    private void OnConfirmButtonClicked()
    {
        PassOnConfigs();
        if (nextScene != null)
        {
            SceneManager.LoadScene(nextScene);
        }
        else
        {
            Debug.LogError("No next scene set in SettlementOptionsUIController");
        }
    }

    private void OnBackButtonClicked()
    {
        SceneManager.LoadScene(previousScene);
    }

    private void PassOnConfigs()
    {
        settlementConfig = (SettlementConfig)ScriptableObject.CreateInstance(typeof(SettlementConfig));
        settlerConfig = (SettlerConfig)ScriptableObject.CreateInstance(typeof(SettlerConfig));
        GameSettings gameSettings;
        //Settlement values
        settlementConfig.startingFood = startingFood.value;
        settlementConfig.startingBuildingMaterial = startingBuildingMaterial.value;
        settlementConfig.startingHuts = startingHuts.value;
        settlementConfig.startingSettlers = startingSettlers.value;
        //Hut values
        settlementConfig.hutInhabitantsMax = inhabitantsMax.value;
        settlementConfig.requiredMaterial = requiredMaterial.value;
        //Settler values
        settlerConfig.maxHunger = maxHunger.value;
        settlerConfig.hungerRate = hungerRate.value;
        settlerConfig.reproductionCooldown = reproductionCooldown.value;
        settlerConfig.hungerThreshold = hungerThreshold.value;
        settlerConfig.movementSpeed = movementSpeed.value;

        gameSettings = FindAnyObjectByType<GameSettings>();
        
        if(gameSettings != null)
        {
            gameSettings.settlementConfig = settlementConfig;
            gameSettings.settlerConfig = settlerConfig;
        }
        else
        {
            Debug.LogWarning("GameSettings not found by SettlementOptionsUIController. Settlement and Settler will use default config");
        }
    }
}
