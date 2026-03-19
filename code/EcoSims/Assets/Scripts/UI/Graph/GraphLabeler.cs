using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;

/// Generates text labels to apply to a graph
public class GraphLabeler : MonoBehaviour
{
    [SerializeField]
    private RectTransform graphBackground;
    [SerializeField]
    private UIGridRenderer gridRenderer;
    [SerializeField]
    private RectTransform xLabelTemplate;
    [SerializeField]
    private RectTransform yLabelTemplate;

    List<RectTransform> labels = new List<RectTransform>();

    private void Start()
    {

        OnShowGraph(10);
    }

    /// Instantiates text labels and calculates their distance and text based on the amount of data points within the graph and its size
    /// Parameters:
    /// secondsPerDatapoint - How many seconds have to pass to record one data point
    public void OnShowGraph(int secondsPerDatapoint)
    {
        Vector2Int numberOfCells = gridRenderer.gridSize;
        RectTransform gridRect = gridRenderer.GetComponent<RectTransform>();
        float graphWidth = gridRect.rect.width;
        float graphHeight = gridRect.rect.height;
        int xIncrement = 1;
        int yIncrement = 1;

        if(numberOfCells.x >= UIGridRenderer.CONDENSE_GRIDCELLS_THRESHOLD)
        {
            xIncrement = 10;
        }

        if(numberOfCells.y >= UIGridRenderer.CONDENSE_GRIDCELLS_THRESHOLD)
        {
            yIncrement = 10;
        }

        for (int y = 0; y < numberOfCells.y; y+=yIncrement)
        {
            RectTransform labelY = Instantiate(yLabelTemplate, gridRect);
            labelY.position = gridRect.transform.position + new Vector3(-17f, ((float)y * graphHeight / (float)numberOfCells.y));
            labelY.GetComponent<TextMeshProUGUI>().text = y.ToString();
            labelY.gameObject.SetActive(true);
            labels.Add(labelY);
        }

        for (int x = 0; x < numberOfCells.x; x += xIncrement)
        {
            RectTransform labelX = Instantiate(xLabelTemplate, gridRect);
            labelX.position = gridRect.transform.position + new Vector3(((float)x * graphWidth / (float)numberOfCells.x), -8f);
            labelX.GetComponent<TextMeshProUGUI>().text = GenerateTimeString(secondsPerDatapoint, x);
            labelX.gameObject.SetActive(true);
            labels.Add(labelX);
        }
    }

    /// Destroys the created labels
    public void OnHideGraph()
    {
        foreach(var label in labels)
        {
            Destroy(label.gameObject);
        }
        labels.Clear();
    }

    private string GenerateTimeString(int secondsPerDatapoint, int increment)
    {
        string ret = ((secondsPerDatapoint * increment) / 60).ToString();
        if (((secondsPerDatapoint * increment) % 60) == 0)
        {
            ret += ":00";
        }
        else
        {
            ret += ":" + ((secondsPerDatapoint * increment) % 60).ToString();
        }
        return ret;
    }
}
