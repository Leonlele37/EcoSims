using TMPro;
using UnityEngine;
using UnityEngine.UI;
 
/// Controls the ending screen UI and links the score counter to GraphWindow
public class EndingScreenScore : MonoBehaviour
{
    private ScoreCounter scoreCounter;
    private GraphWindow graph;
    [SerializeField]
    private TextMeshProUGUI textLabel;
    [SerializeField]
    private TextMeshProUGUI savedScreenshotLabel;
    [SerializeField]
    private Button saveGraphButton;
    [SerializeField]
    private Button exitGameButton;

    private string filename = "screenshot.png";

    // Start is called before the first frame update
    void Start()
    {
        scoreCounter = FindAnyObjectByType<ScoreCounter>();
        graph = FindAnyObjectByType<GraphWindow>();
        graph.HideGraph();
        graph.ShowGraph();
        textLabel.SetText(scoreCounter.GetScore().ToString());
        saveGraphButton.onClick.AddListener(SaveGraphScreenshot);
        exitGameButton.onClick.AddListener(ExitGame);
    }

    private void SaveGraphScreenshot()
    {
        string path = Application.persistentDataPath + "/" + filename;
        ScreenCapture.CaptureScreenshot(path);
        savedScreenshotLabel.SetText("saved Screenshot at: " + path);
    }

    private void ExitGame()
    {
        Application.Quit();
    }
}
