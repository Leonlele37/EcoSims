using UnityEngine;
using UnityEngine.UI;

public class UIGridRenderer : Graphic
{
    /// How many cells the grid needs to have on one axis before they get omitted
    public const int CONDENSE_GRIDCELLS_THRESHOLD = 30;
    /// How many grid cells will be omitted once CONDENSE_GRIDCELLS_THRESHOLD is reached
    public const int CONDENSED_GRID_CELLS = 10;
    /// Defines the maximum data points the x and y axis can hold
    public Vector2Int gridSize = new Vector2Int(1, 1);
    /// How thick the gridlines are
    public float thickness;

    float width, height, cellWidth, cellHeight;

    [SerializeField]
    private RectTransform yLabel, xLabel;

    /// Generates mesh of grid cells according to values in UIGridRenderer's fields
    /// Parameters:
    /// vh - VertexHelper used to instantiate vertices to form the grid
    protected override void OnPopulateMesh(VertexHelper vh)
    {
        vh.Clear();

        width = rectTransform.rect.width;
        height = rectTransform.rect.height;

        cellWidth = width / (float)gridSize.x;
        cellHeight = height / (float)gridSize.y;
        int count = 0;

        if(gridSize.x >= CONDENSE_GRIDCELLS_THRESHOLD && gridSize.y < CONDENSE_GRIDCELLS_THRESHOLD)
        {
            cellWidth = cellWidth * (float)CONDENSED_GRID_CELLS;
            for (int y = 0; y < gridSize.y; y++)
            {
                for (int x = 0; x < gridSize.x; x = x+CONDENSED_GRID_CELLS)
                {
                    DrawCell(x, y, count, vh);
                    count++;
                }
            }
        }

        if(gridSize.y >= CONDENSE_GRIDCELLS_THRESHOLD && gridSize.x  < CONDENSE_GRIDCELLS_THRESHOLD)
        {
            cellHeight = cellHeight * (float) CONDENSED_GRID_CELLS;
            for (int y = 0; y < gridSize.y; y=y+CONDENSED_GRID_CELLS)
            {
                for (int x = 0; x < gridSize.x; x++)
                {
                    DrawCell(x, y, count, vh);
                    count++;
                }
            }
        }

        if(gridSize.y >= CONDENSE_GRIDCELLS_THRESHOLD && gridSize.x >= CONDENSE_GRIDCELLS_THRESHOLD)
        {
            cellHeight = cellHeight * (float) CONDENSED_GRID_CELLS;
            cellWidth = cellWidth * (float) CONDENSED_GRID_CELLS;
            for (int y = 0; y < gridSize.y; y=y+ CONDENSED_GRID_CELLS)
            {
                for (int x = 0; x < gridSize.x; x=x+CONDENSED_GRID_CELLS)
                {
                    DrawCell(x, y, count, vh);
                    count++;
                }
            }
        }

        if (gridSize.y < CONDENSE_GRIDCELLS_THRESHOLD && gridSize.x < CONDENSE_GRIDCELLS_THRESHOLD)
        {
            for (int y = 0; y < gridSize.y; y++)
            {
                for (int x = 0; x < gridSize.x; x++)
                {
                    DrawCell(x, y, count, vh);
                    count++;
                }
            }
        }
    }

    private void DrawCell(int x, int y, int index, VertexHelper vh)
    {
        float xPos = cellWidth * x;
        float yPos = cellHeight * y;
        float xlastCellOffset = 0f;
        float ylastCellOffset = 0f;
        if(gridSize.x >= CONDENSE_GRIDCELLS_THRESHOLD)
        {
            xPos = xPos / (float) CONDENSED_GRID_CELLS;
            if (x + 10 > gridSize.x)
            {
                xlastCellOffset = (x + CONDENSED_GRID_CELLS - gridSize.x) * cellWidth/ CONDENSED_GRID_CELLS;
            }
        }
        if(gridSize.y >= CONDENSE_GRIDCELLS_THRESHOLD)
        {
            yPos = yPos / (float) CONDENSED_GRID_CELLS;
            if (y + 10 > gridSize.y)
            {
                ylastCellOffset = (y + CONDENSED_GRID_CELLS - gridSize.y) * cellHeight / CONDENSED_GRID_CELLS;
            }
        }

        UIVertex vertex = UIVertex.simpleVert;
        vertex.color = color;

        vertex.position = new Vector3(xPos, yPos);
        vh.AddVert(vertex);

        vertex.position = new Vector3(xPos, yPos + cellHeight - ylastCellOffset);
        vh.AddVert(vertex);

        vertex.position = new Vector3(xPos + cellWidth - xlastCellOffset, yPos + cellHeight - ylastCellOffset);
        vh.AddVert(vertex);

        vertex.position = new Vector3(xPos + cellWidth - xlastCellOffset, yPos);
        vh.AddVert(vertex);

        float widthSqr = thickness * thickness;
        float distanceSqr = widthSqr / 2f;
        float distance = Mathf.Sqrt(distanceSqr);

        vertex.position = new Vector3(xPos + distance, yPos + distance);
        vh.AddVert(vertex);

        vertex.position = new Vector3(xPos + distance, yPos + cellHeight - distance - ylastCellOffset);
        vh.AddVert(vertex);

        vertex.position = new Vector3(xPos + cellWidth - distance - xlastCellOffset, yPos + cellHeight - distance - ylastCellOffset);
        vh.AddVert(vertex);

        vertex.position = new Vector3(xPos + cellWidth - distance - xlastCellOffset, yPos + distance);
        vh.AddVert(vertex);

        int offset = index * 8;

        //Left Edge
        vh.AddTriangle(offset + 0, offset + 1, offset + 5);
        vh.AddTriangle(offset + 5, offset + 4, offset + 0);

        //Top Edge
        vh.AddTriangle(offset + 1, offset + 2, offset + 6);
        vh.AddTriangle(offset + 6, offset + 5, offset + 1);

        //Right Edge
        vh.AddTriangle(offset + 2, offset + 3, offset + 7);
        vh.AddTriangle(offset + 7, offset + 6, offset + 2);

        //Bottom Edge
        vh.AddTriangle(offset + 3, offset + 0, offset + 4);
        vh.AddTriangle(offset + 4, offset + 7, offset + 3);
    }
}
