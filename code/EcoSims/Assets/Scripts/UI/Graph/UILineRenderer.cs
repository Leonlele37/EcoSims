using System.Collections.Generic;
using System.Drawing;
using UnityEngine;
using UnityEngine.UI;

/// Renders the line based off of one list of Vector2s
public class UILineRenderer : Graphic
{
    /// Width and height of UIGridRenderer the line is calculated for
    public Vector2Int gridSize;
    /// Reference to UIGridRenderer the line is calculated for
    public UIGridRenderer grid;
    /// List of data points that form the line graph 
    public List<Vector2> points;


    private float width, height, unitWidth, unitHeight;
    /// Thickness of the line graph
    public float thickness = 2f;

    private void Update()
    {
        if (grid != null)
        {
            if (gridSize != grid.gridSize) 
            {
                gridSize = grid.gridSize;
                SetVerticesDirty();
            }
        }
    }
    
    ///Generates a mesh to form the line it's representing
    ///Parameters:
    ///vh - VertexHelper used to generate vertices of the line mesh
    protected override void OnPopulateMesh(VertexHelper vh)
    {
        vh.Clear();

        width = rectTransform.rect.width;
        height = rectTransform.rect.height;

        unitWidth = width / (float) gridSize.x;
        unitHeight = height / (float) gridSize.y;

        if (points.Count < 2)
        {
            return;
        }

        float angle = 0;

        for (int i = 0; i < points.Count; i++)
        { 
            Vector2 point = points[i];

            if(i<points.Count-1)
            {
                angle = GetAngle(points[i], points[i + 1]) + 45f;
            }

            DrawVerticesForPoint(point, vh, angle);
        }

        for (int i = 0; i < points.Count-1; i++) 
        {
            int index = i * 2;
            vh.AddTriangle(index + 0, index + 1, index + 3);
            vh.AddTriangle(index + 3, index + 2, index + 0);
        }
    }

    /// Calculates the angle of a line between two points
    public float GetAngle(Vector2 start, Vector2 end)
    {
        return (float)(Mathf.Atan2(end.y - start.y, start.x - end.x) * (180 / Mathf.PI));
    }

    private void DrawVerticesForPoint(Vector2 point, VertexHelper vh, float angle)
    {
        UIVertex vertex = UIVertex.simpleVert;
        vertex.color = color;

        vertex.position = Quaternion.Euler(0, 0, angle) * new Vector3(-thickness / 2, 0);
        vertex.position += new Vector3(unitWidth * point.x, unitHeight * point.y);
        vh.AddVert(vertex);

        vertex.position = Quaternion.Euler(0, 0, angle) * new Vector3(thickness / 2, 0);
        vertex.position += new Vector3(unitWidth * point.x, unitHeight * point.y);
        vh.AddVert(vertex);
    }
}
