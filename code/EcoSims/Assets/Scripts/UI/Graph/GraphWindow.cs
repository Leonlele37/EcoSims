using System.Collections.Generic;
using UnityEngine;

/// Is called to show or hide the graph made by UIGridRenderer, UILineRenderer and GraphLabeler
public class GraphWindow : MonoBehaviour
{
    [SerializeField]
    private RectTransform graphBackground;
    [SerializeField]
    private GraphLabeler graphLabeler;
    [SerializeField]
    private UIGridRenderer grid;
    [SerializeField]
    private List<UILineRenderer> lines;
    [SerializeField]
    private UILineRenderer lineRendererPrefab;

    /// Tells UIGridRenderer, UILineRenderer and GraphLabeler to generate the graph
    public void ShowGraph()
    {
        ScoreCounter scoreCounter = FindAnyObjectByType<ScoreCounter>();
        int secondsPerDataPoint = scoreCounter.GetSecondsBetweenDataPoints();
        Vector2Int graphMaxValues = new Vector2Int(scoreCounter.GetDataPointsAmount(), scoreCounter.GetMaxCreatures());
        grid.gridSize = graphMaxValues;
        List<List<Vector2>> lineList = scoreCounter.GetDataPoints();
        List<Color> lineColors = scoreCounter.GetLineColors();
        
        
        lines.Clear();

        int counter = 0;
        foreach(var line in lineList)
        {
            UILineRenderer newLine = Instantiate(lineRendererPrefab, grid.rectTransform);
            foreach(var dataPoint in line)
            {
                newLine.points.Add(dataPoint);
            }
            newLine.color = lineColors[counter];
            counter++;
            lines.Add(newLine);
        }

        graphLabeler.OnShowGraph(secondsPerDataPoint);
        graphBackground.gameObject.SetActive(true);
    }

    /// Tells GraphBackground to hide the graph and GraphLabeler to destroy its labels
    public void HideGraph()
    {
        foreach(var line in lines)
        {
            Destroy(line.gameObject);
        }
        lines.Clear();
        graphBackground.gameObject.SetActive(false);
        graphLabeler.OnHideGraph();
    }
}
