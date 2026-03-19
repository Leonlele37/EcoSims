using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;




///Gathers information about animal and settler population 
///and calculates the score based on Simpson's Diversity Index
///
///The formula of Simpson's Index is D = 1 - sum(n(n-1)) / (N(N-1)) 
///where n is the population of a single species and N is the total population.
///Its value is between 0 and 1 with 1 being the best score.
///ScoreCounter multiplies this value by 1000 to get the score.
public class ScoreCounter : MonoBehaviour
{

    /// Timers that delay data gathering
    [SerializeField]
    private int secondsBetweenDatapoints = 10;
    private float dataRecordingTimer = 0f;
    private float scoreUpdateInterval = 1f;
    private float scoreUpdateTimer = 0f;


    ///Max x and y values of data points to use when showing GraphWindow.
    private int maxCreatures = 0;
    private int dataPointsAmount = 0;

    /// A list that consists of lists of x(time) and y(population) values to send to the GraphWindow.
    /// Each inner list represents one line graph on the GraphWindow.
    private List<List<Vector2>> dataPoints = new List<List<Vector2>>();
    private List<Color> lineColors = new List<Color>();


    ///Connections needed to gather the data.
    private SimulationManager simulationManager;
    private Settlement settlement;
    private List<SpeciesConfig> speciesConfigs = new List<SpeciesConfig>();


    ///UI Field to display score and the current calculated score.
    private IntegerField scoreDisplay = null;
    private int currentScore = 0;


    /// Flag for displaying the biodiversity loss condition
    private bool bioDiversityLost = false;



    ///Initializes the connections to the SimulationManager, Settlement and ScoreDisplay to set up gathering and displaying data.
    ///The amount of different species are also checked and their graph line colors initialized.
    ///DontDestroyOnLoad is set up to let score data persist into the ending scene.
    void Start()
    {
        simulationManager = FindAnyObjectByType<SimulationManager>();
        if (simulationManager == null) {
            Debug.LogWarning("ScoreCounter couldn't find SimulationManager");
        }
        speciesConfigs = simulationManager.GetSpeciesConfigs();
        foreach (var config in speciesConfigs)
        {
            if(config.isPredator)
            {
                lineColors.Add(Color.red);
            }
            else
            {
                lineColors.Add(Color.blue);
            }
                dataPoints.Add(new List<Vector2>());
        }
        dataPoints.Add(new List<Vector2>());
        lineColors.Add(Color.black);
        settlement = FindAnyObjectByType<Settlement>();
        scoreDisplay = FindAnyObjectByType<SimulationUIController>().GetScoreDisplay();

        DontDestroyOnLoad(gameObject);
    }


    /// Calls data gathering methods while in the Simulation Scene.
    void Update()
    {
        if (SceneManager.GetActiveScene().name == "SimulationScene")
        {
            dataRecordingTimer += Time.deltaTime;
            if (dataRecordingTimer > secondsBetweenDatapoints) {
                CountSpecies();
                dataRecordingTimer = 0;
            }

            scoreUpdateTimer += Time.deltaTime;
            if (scoreUpdateTimer > scoreUpdateInterval && scoreDisplay != null)
            {
                UpdateScoreDisplay();
                scoreUpdateTimer = 0;
            }
        }
    }

    /// Gathers data on population for the score display. Calculation based on Simpson's Diversity Index
    private void UpdateScoreDisplay()
    {
        List<float> creatureCountList = new List<float>();
        float currentCreatureCount = 0f;
        float totalCreatureCount = 0f;
        //Adding Getting the total number of creatures for the Simpson index formula
        foreach (var config in speciesConfigs) {
            currentCreatureCount = (float) simulationManager.GetAliveCount(config);
            creatureCountList.Add(currentCreatureCount);
            totalCreatureCount += currentCreatureCount;
        }
        currentCreatureCount = settlement.GetSettlerCount();
        totalCreatureCount += currentCreatureCount;
        creatureCountList.Add(currentCreatureCount);

        //Applying formula
        float sum = 0;
        foreach(float speciesCreatureCount in creatureCountList)
        {
            sum += speciesCreatureCount * (speciesCreatureCount - 1f) / (totalCreatureCount * (totalCreatureCount - 1f));
        }
        sum = 1 - sum;

        //Multiplying by 1000 to make the score look more appealing since a range between 0 and 1 doesn't look like it's changing much
        scoreDisplay.value = (int) (sum * 1000);
        currentScore = (int) (sum * 1000);
    }

    /// Gathers population data for use in the GraphWindow
    private void CountSpecies()
    {
        dataPointsAmount++;
        int currentList = 0;
        foreach (SpeciesConfig config in speciesConfigs)
        {
            int animalCount = simulationManager.GetAliveCount(config);
            if(animalCount == 0)
            {
                bioDiversityLost = true;
                SceneManager.LoadScene("EndingScreen");
            }
            dataPoints[currentList].Add(new Vector2(dataPointsAmount, animalCount));
            if (animalCount > maxCreatures)
            {
                maxCreatures = animalCount;
            }
            currentList++;
        }

        int settlerCount = settlement.GetSettlerCount();
        dataPoints[currentList].Add(new Vector2(dataPointsAmount, settlerCount));
        if(settlerCount > maxCreatures)
        {
            maxCreatures = settlerCount;
        }
    }


    ///Returns the data points for line graph construction.
    public List<List<Vector2>> GetDataPoints()
    {
        return dataPoints;
    }


    /// Returns list of colors for graph construction
    public List<Color> GetLineColors()
    {
        return lineColors;
    }


    /// Returns delay between data points gathered for labeling the x-Axis of GraphWindow
    public int GetSecondsBetweenDataPoints()
    {
        return (int) secondsBetweenDatapoints;
    }


    /// Returns how many data points were gathered during the elapsed time on a single graph
    /// since all line graphs gathered are the same length

    public int GetDataPointsAmount()
    {
        return dataPointsAmount;
    }


    ///Returns maximum amount of creatures for y-axis labeling of graph
    public int GetMaxCreatures()
    {
        return maxCreatures;
    }


    ///Returns last calculated score
    public int GetScore()
    {
        return currentScore;
    }


    /// Returns whether the simulation was ended due to losing a species
    public bool GetBioDiversityLost()
    {
        return bioDiversityLost;
    }


    ///Allows you to set the settlement since no settlement exists at ScoreCounter instantiation.
    ///Parameters:
    ///settlement - The settlement within the simulation</param>
    public void SetSettlement(Settlement settlement)
    {
        this.settlement = settlement;
    }

}
