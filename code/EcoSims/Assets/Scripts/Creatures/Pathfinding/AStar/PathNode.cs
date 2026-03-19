using UnityEngine;
using UnityEngine.Tilemaps;

/// A node representing one grid coordinate on the tilemap used to calculate in PathfindingAStar
public class PathNode
{
    private Tilemap tilemap;
    private Grid grid;
    ///x coordinate on the grid
    public int x,
    /// y coordinate on the grid
        y;
    /// Cost from starting node to current node
    public int gCost,
        /// Heuristic cost from current node to target node
        hCost,
        /// Total estimated cost of the path
        fCost;

    /// Previous node on the path
    public PathNode cameFromNode;

    /// Constructor for PathNode
    /// Parameters:
    /// tilemap - Tilemap on which the node should represent a coordinate
    /// x - x coordinate on the grid and tilemap
    /// y - y coordinate on the grid and tilemap
    public PathNode(Tilemap tilemap, int x, int y)
    {
        this.tilemap = tilemap;
        grid = tilemap.layoutGrid;
        this.x = x;
        this.y = y;
    }

    /// Calculates total estimated cost of the path from the starting node to this node to the target node
    public void CalculateFCost()
    {
        fCost = gCost + hCost;
    }

    ///Returns a string that represents where the node is, which previous node was visited and how much the different costs are.
    public override string ToString()
    {
        string previousNodeString = string.Empty;
        if(cameFromNode != null)
        {
            previousNodeString = cameFromNode.x + "," + cameFromNode.y;
        }
        return "position: " + x + "," + y + " came from: " + previousNodeString + "gCost: " + gCost + " hCost: " + hCost + " fCost: " + fCost;
    }

    ///Returns whether this node has the same position as another.
    public bool Equals(PathNode other)
    {
        if(other.x == this.x && other.y == this.y) { return true; }
        return false;
    }
}
