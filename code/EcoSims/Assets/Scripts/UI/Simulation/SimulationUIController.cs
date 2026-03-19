using Creatures;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;


/// Manages the user interface elements for the simulation.
/// Handles UI interactions including pause/play functionality and various action buttons.
/// Updates UI elements based on game state and user input.
public class SimulationUIController : MonoBehaviour
{
    private VisualElement ui;

    //Toolbar elements
    private Button optionsButton, pauseButton, hunterButton, houseButton, gatheringButton;
    //Toolbar Popout elements
    VisualElement toolbarPopout;
    private Button minusHuntersButton, plusHuntersButton, minusGatherersButton, plusGatherersButton, gatheringTileButton, huntingTargetButton;
    private IntegerField settlerCount, hunterCount, gathererCount;
    //Options menu elements
    private VisualElement optionsContainer;
    private Button unpauseButton, endScreenButton;
    private Slider audioSlider;

    //Score display
    private IntegerField score;
    private IntegerField buildingMaterialCount;
    private IntegerField foodCount;

    private GridController gridcontroller;
    private Settlement settlement;
    [SerializeField]
    private Hut hutPrefab;

    [SerializeField] private Sprite pauseSprite;   // icon when running
    [SerializeField] private Sprite playSprite;    // icon when paused
    [SerializeField] private Sprite preyTargetSprite, predatorTargetSprite;

    private bool isHouseButtonActive = false;
    private bool isGatheringTileButtonActive = false;

    private void Awake()
    {
        ui = GetComponent<UIDocument>().rootVisualElement;
    }

    private void Start()
    {
        gridcontroller = GameObject.FindAnyObjectByType<GridController>();
    }

    private void OnEnable()
    {
        // Toolbar elements
        optionsButton = ui.Q<Button>("OptionsButton");
        optionsButton.clicked += OnOptionsButtonClicked;

        pauseButton = ui.Q<Button>("PauseButton");
        pauseButton.clicked += OnPauseButtonClicked;

        hunterButton = ui.Q<Button>("HunterButton");
        hunterButton.clicked += OnHunterButtonClicked;

        gatheringButton = ui.Q<Button>("GatherButton");
        gatheringButton.clicked += OnGatheringButtonClicked;

        houseButton = ui.Q<Button>("HouseButton");
        houseButton.clicked += OnHouseButtonClicked;

        //Toolbar popout elements

        toolbarPopout = ui.Q<VisualElement>("ToolbarPopout");

        minusHuntersButton = ui.Q<Button>("MinusHuntersButton");
        minusHuntersButton.clicked += OnMinusHuntersButtonClicked;

        plusHuntersButton = ui.Q<Button>("PlusHuntersButton");
        plusHuntersButton.clicked += OnPlusHuntersButtonClicked;

        minusGatherersButton = ui.Q<Button>("MinusGatherersButton");
        minusGatherersButton.clicked += OnMinusGatherersButtonClicked;

        plusGatherersButton = ui.Q<Button>("PlusGatherersButton");
        plusGatherersButton.clicked += OnPlusGatherersButtonClicked;

        settlerCount = ui.Q<IntegerField>("SettlerCount");
        hunterCount = ui.Q<IntegerField>("HunterCount");
        gathererCount = ui.Q<IntegerField>("GathererCount");

        gatheringTileButton = ui.Q<Button>("GatheringTileButton");
        gatheringTileButton.clicked += OnGatheringTileButtonClicked;
        
        huntingTargetButton = ui.Q<Button>("HuntingTargetButton");
        huntingTargetButton.clicked += OnHuntingTargetButtonClicked;

        //Options menu elements

        optionsContainer = ui.Q<VisualElement>("OptionsContainer");

        unpauseButton = ui.Q<Button>("Unpause");
        unpauseButton.clicked += OnUnpauseButtonClicked;

        endScreenButton = ui.Q<Button>("EndScreen");
        endScreenButton.clicked += OnEndScreenButtonClicked;

        audioSlider = ui.Q<Slider>("Audio");
        audioSlider.RegisterValueChangedCallback(v =>
        {
            AudioListener.volume = v.newValue;
            Save();
        });

        if (PlayerPrefs.HasKey("musicVolume"))
        {
            Load();
        }
        else
        {
            PlayerPrefs.SetFloat("musicVolume", 1);
            Load();
        }

        //Score display

        score = ui.Q<IntegerField>("Score");
        buildingMaterialCount = ui.Q<IntegerField>("BuildingMaterial");
        foodCount = ui.Q<IntegerField>("Food");
}



    private void OnOptionsButtonClicked()
    {
        Time.timeScale = 0f;
        optionsContainer.style.display = DisplayStyle.Flex;
    }

    private void OnPauseButtonClicked()
    {
        if (Time.timeScale > 0f)
        {
            FindAnyObjectByType<GraphWindow>().ShowGraph();
            // pause
            Time.timeScale = 0f;
            if (playSprite != null)
                pauseButton.style.backgroundImage = new StyleBackground(playSprite);
        }
        else
        {
            FindAnyObjectByType<GraphWindow>().HideGraph();
            // resume
            Time.timeScale = 1f;
            if (pauseSprite != null)
                pauseButton.style.backgroundImage = new StyleBackground(pauseSprite);
        }
    }

    private void OnHunterButtonClicked()
    {

        if (toolbarPopout.style.display == DisplayStyle.None || plusGatherersButton.style.display == DisplayStyle.Flex)
        {
            UpdateSettlerCount();
            minusGatherersButton.style.display = DisplayStyle.None;
            plusGatherersButton.style.display = DisplayStyle.None;
            minusHuntersButton.style.display = DisplayStyle.Flex;
            plusHuntersButton.style.display= DisplayStyle.Flex;
            gathererCount.style.display = DisplayStyle.None;
            hunterCount.style.display = DisplayStyle.Flex;
            toolbarPopout.style.backgroundColor = new Color(0.5f, 0f, 0f);
            toolbarPopout.style.display = DisplayStyle.Flex;
        }
        else
        {
            toolbarPopout.style.display = DisplayStyle.None;
        }
    }

    private void OnHouseButtonClicked()
    {
        if (isHouseButtonActive)
        {
            gridcontroller.SetPlacementMode(PlacementMode.None);
            isHouseButtonActive = false;
        }
        else
        {
            gridcontroller.SetPlacementMode(PlacementMode.GameObject);
            gridcontroller.SetPlacementObject(hutPrefab);
            isHouseButtonActive = true;
            isGatheringTileButtonActive = false;
        }
    }

    private void OnGatheringButtonClicked()
    {
        if (toolbarPopout.style.display == DisplayStyle.None || plusHuntersButton.style.display == DisplayStyle.Flex)
        {
            UpdateSettlerCount();
            minusGatherersButton.style.display = DisplayStyle.Flex;
            plusGatherersButton.style.display = DisplayStyle.Flex;
            minusHuntersButton.style.display = DisplayStyle.None;
            plusHuntersButton.style.display = DisplayStyle.None;
            gathererCount.style.display = DisplayStyle.Flex;
            hunterCount.style.display = DisplayStyle.None;
            toolbarPopout.style.backgroundColor = new Color(0f, 0.5f, 0.05f);
            toolbarPopout.style.display = DisplayStyle.Flex;
        }
        else
        {
            toolbarPopout.style.display = DisplayStyle.None;
        }
    }
    private void OnGatheringTileButtonClicked()
    {
        if (isGatheringTileButtonActive)
        {
            gridcontroller.SetPlacementMode(PlacementMode.None);
            isGatheringTileButtonActive = false;
        }
        else
        {
            gridcontroller.SetPlacementMode(PlacementMode.GatheringSelector);
            isHouseButtonActive = false;
            isGatheringTileButtonActive = true;
        }
    }

    private void OnHuntingTargetButtonClicked()
    {
        if (SettlerBehaviour.GetHuntingTargetIsPredator())
        {
            SettlerBehaviour.SetHuntingTarget(false);
            huntingTargetButton.style.backgroundImage = new StyleBackground(preyTargetSprite);
        }
        else
        {
            SettlerBehaviour.SetHuntingTarget(true);
            huntingTargetButton.style.backgroundImage = new StyleBackground(predatorTargetSprite);
        }
    }


    private void OnMinusHuntersButtonClicked()
    {
        settlement = FindAnyObjectByType<Settlement>();
        bool isChanged = settlement.GiveJobToSettler(Job.Hunter, Job.None);
        if (isChanged)
        {
            UpdateSettlerCount();
        }
    }

    private void OnPlusHuntersButtonClicked()
    {
        settlement = FindAnyObjectByType<Settlement>();
        bool isChanged = settlement.GiveJobToSettler(Job.None, Job.Hunter);
        if (isChanged)
        {
            UpdateSettlerCount();
        }
    }



    private void OnMinusGatherersButtonClicked()
    {
        settlement = FindAnyObjectByType<Settlement>();
        bool isChanged = settlement.GiveJobToSettler(Job.Gatherer, Job.None);
        if (isChanged)
        {
            UpdateSettlerCount();
        }
    }

    private void OnPlusGatherersButtonClicked()
    {
        settlement = FindAnyObjectByType<Settlement>();
        bool isChanged = settlement.GiveJobToSettler(Job.None, Job.Gatherer);
        if (isChanged)
        {
            UpdateSettlerCount();
        }
    }

    /// Updates the settler count displayed in the UI
    public void UpdateSettlerCount()
    {
        Settlement settlement = FindAnyObjectByType<Settlement>();
        settlerCount.value = settlement.GetJobCount(Job.None);
        hunterCount.value = settlement.GetJobCount(Job.Hunter);
        gathererCount.value = settlement.GetJobCount(Job.Gatherer);
    }

    private void OnUnpauseButtonClicked()
    {
        Time.timeScale = 1f;
        optionsContainer.style.display = DisplayStyle.None;
    }

    private void OnEndScreenButtonClicked()
    {
        SceneManager.LoadScene("EndingScreen");
    }

    /// Updates the food counter the UI displays
    /// Parameters:
    /// value - amount of food in the settlement
    public void UpdateFoodCounter(int value)
    {
        foodCount.value = value;
    }

    /// Updates building material counter the UI displays
    /// Parameters:
    /// value - amount of building material in the settlement
    public void UpdateBuildingMaterialCounter(int value)
    {
        buildingMaterialCount.value = value;
    }

    private void Load()
    {
        audioSlider.value = PlayerPrefs.GetFloat("musicVolume");
    }

    private void Save()
    {
        PlayerPrefs.SetFloat("musicVolume", audioSlider.value);
    }

    /// Returns the score display that's displayed within the simulation
    public IntegerField GetScoreDisplay()
    {
        return score;
    }
}
