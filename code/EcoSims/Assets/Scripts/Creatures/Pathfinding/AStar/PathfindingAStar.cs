using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Tilemaps;



/// Type of creature that wants to request a path.
public enum CreatureType
{
    Settler,
    Animal
}

///PathfindingAStar is an implementation of the A* pathfinding algorithm.
///You need to give the function "FindPath()" a starting coordinate, ending coordinate(in grid/tilemap space) and what type of creature wants to get a path(to decide which tiles are walkable)
///Then, it returns a list of pathnodes(that contain cell coordinates on the tilemap) that you can iterate through on every step to get to your destination.
///An empty list gets returned if there is no path between the start and end point.
///
///If the target is moving, the function needs to be called again to calculate another path, but calling it often might be too costly.
public class PathfindingAStar
{
    /// Costs of moving from tile to tile
    private const int MOVE_STRAIGHT_COST = 10;
    private const int MOVE_DIAGONAL_COST = 14;

    /// Connections needed for walkability calculation
    private Tilemap tilemap;
    private TileManager tileManager;
    /// List of nodes that haven't been checked
    private List<PathNode> openList;
    /// List of nodes that have been checked
    private List<PathNode> closedList;
    /// 
    private Dictionary<(int x, int y), PathNode> pathNodeDict;

    BoundsInt bounds;

    /// Constructor for PathfindingAStar
    /// Parameters:
    /// tilemap - The Tilemap the path is calculated on.
    /// tileManager - The TileManager that recognizes the state of tiles on the tilemap.
    public PathfindingAStar(Tilemap tilemap, TileManager tileManager)
    {
        this.tilemap = tilemap;
        this.tileManager = tileManager;
    }

    /// Returns a list of PathNodes that form a path from startPosition to endPosition for the given creatureType
    /// Parameters:
    /// startPosition - Coordinates of the tile the path starts on
    /// endPosition - Coordinates of the tile the path should end on
    /// creatureType - Type of creature the path will be generated for
    public List<PathNode> FindPath(Vector3Int startPosition, Vector3Int endPosition, CreatureType creatureType)
    {
        PathNode startNode = new PathNode(tilemap, startPosition.x, startPosition.y);
        PathNode endNode = new PathNode(tilemap, endPosition.x, endPosition.y);
        pathNodeDict = new Dictionary<(int x, int y), PathNode>();

        tilemap.CompressBounds();
        bounds = tilemap.cellBounds;

        openList = new List<PathNode>();
        closedList = new List<PathNode>();

        if(!isWalkable(startNode, creatureType) || !isWalkable(endNode, creatureType) || startNode.Equals(endNode))
        {
            return openList;
        }

        for(int i = bounds.min.x; i <= bounds.max.x; i++)
        {
            for(int j = bounds.min.y; j <= bounds.max.y; j++)
            {
                PathNode pathNode = new PathNode(tilemap, i, j);
                pathNode.gCost = int.MaxValue;
                pathNode.CalculateFCost();
                pathNode.cameFromNode = null;
                pathNodeDict.Add((i, j), pathNode);
            }
        }

        startNode.gCost = 0;
        startNode.hCost = CalculateDistanceCost(startNode, endNode);
        startNode.CalculateFCost();
        openList.Add(startNode);

        while (openList.Count > 0)
        {
            PathNode currentNode = GetLowestFCostNode(openList);
            if (currentNode.Equals(endNode))
            {
                //Reached final node
                return CalculatePath(currentNode);
            }
            openList.Remove(currentNode);
            closedList.Add(currentNode);

            foreach (PathNode neighbourNode in GetNeighbourList(currentNode, creatureType))
            {
                if (closedList.Contains(neighbourNode)) continue;

                int tentativeGCost = currentNode.gCost + CalculateDistanceCost(currentNode, neighbourNode);
                if (tentativeGCost < neighbourNode.gCost)
                {
                    neighbourNode.cameFromNode = currentNode;
                    neighbourNode.gCost = tentativeGCost;
                    neighbourNode.hCost = CalculateDistanceCost(neighbourNode, endNode);
                    neighbourNode.CalculateFCost();

                    if (!openList.Contains(neighbourNode))
                    {
                        openList.Add(neighbourNode);
                    }
                }
            }
        }
        Debug.Log("Keinen Pfad zum Zieltile gefunden");
        //Out of nodes on the openList
        return new List<PathNode>();
    }

    private List<PathNode> GetNeighbourList(PathNode node, CreatureType creatureType)
    {
        List<PathNode> neighbourList = new List<PathNode>();
        PathNode currentNode;

        if (node.x - 1 >= bounds.min.x)
        {
            //Left
            currentNode = GetNode(node.x - 1, node.y);
            if (isWalkable(currentNode, creatureType)) neighbourList.Add(currentNode);
            //Left Down
            if (node.y - 1 >= bounds.min.y)
            {
                currentNode = GetNode(node.x - 1, node.y - 1);
                if (isWalkable(currentNode, creatureType)) neighbourList.Add(currentNode);
            }
            //Left Up
            if (node.y + 1 <= bounds.max.y)
            {
                currentNode = GetNode(node.x - 1, node.y + 1);
                if (isWalkable(currentNode, creatureType)) neighbourList.Add(currentNode);
            }
        }
        if (node.x + 1 < bounds.max.x)
        {
            //Right
            currentNode = GetNode(node.x + 1, node.y);
            if (isWalkable(currentNode, creatureType)) neighbourList.Add(currentNode);
            //Right Down
            if (node.y - 1 >= bounds.min.y)
            {
                currentNode = GetNode(node.x + 1, node.y - 1);
                if (isWalkable(currentNode, creatureType)) neighbourList.Add(currentNode);
            }//Right Up
            if (node.y + 1 < bounds.max.y)
            {
                currentNode = GetNode(node.x + 1, node.y + 1);
                if (isWalkable(currentNode, creatureType)) neighbourList.Add(currentNode);
            }
        }
        //Down
        if (node.y - 1 >= bounds.min.y)
        {
            currentNode = GetNode(node.x, node.y - 1);
            if (isWalkable(currentNode, creatureType)) neighbourList.Add(currentNode);
        }
        //Up
        if (node.y + 1 <= bounds.max.y)
        {
            currentNode = GetNode(node.x, node.y + 1);
            if (isWalkable(currentNode, creatureType)) neighbourList.Add(currentNode);
        }
        return neighbourList;
    }
    private PathNode GetNode(int x, int y)
    {
        PathNode retNode = null;
        pathNodeDict.TryGetValue((x, y), out retNode);
        if(retNode == null)
        {
            Debug.Log("retNode in getNode = null");
        }

        return retNode;
    }

    private List<PathNode> CalculatePath(PathNode endNode)
    {
        List<PathNode> path = new List<PathNode>();
        path.Add(endNode);
        PathNode currentNode = endNode;
        while (currentNode.cameFromNode != null)
        {
            path.Add(currentNode.cameFromNode);
            currentNode = currentNode.cameFromNode;
        }
        path.Reverse();
        return path;
    }

    private int CalculateDistanceCost(PathNode a, PathNode b)
    {
        int xDistance = Mathf.Abs(a.x - b.x);
        int yDistance = Mathf.Abs(a.y - b.y);
        int remaining = Mathf.Abs(xDistance - yDistance);
        return MOVE_DIAGONAL_COST * Mathf.Min(xDistance, yDistance) + MOVE_STRAIGHT_COST * remaining;
    }

    private PathNode GetLowestFCostNode(List<PathNode> pathNodeList)
    {
        PathNode lowestFCostNode = pathNodeList[0];
        for (int i = 1; i < pathNodeList.Count; i++)
        {
            if (pathNodeList[i].fCost < lowestFCostNode.fCost)
            {
                lowestFCostNode = pathNodeList[i];
            }
        }
        if(lowestFCostNode == null)
        {
            Debug.Log("lowestFCostNode ist null");
        }
        return lowestFCostNode;
    }

    private bool isWalkable(PathNode node, CreatureType creatureType) 
    {
        bool isWalkable = false;
        TileType tileType = tileManager.GetTileType(new Vector3Int(node.x, node.y));

        switch (creatureType)
        {
            case CreatureType.Animal:
                switch (tileType)
                {
                    case TileType.Grass:
                        isWalkable = true;
                        break;

                    case TileType.Settlement:
                        isWalkable = false;
                        break;

                    case TileType.Empty:
                        isWalkable = false;
                        break;
                    case TileType.Dirt:
                        isWalkable = true;
                        break;
                }
                break;


            case CreatureType.Settler:
                switch (tileType)
                {
                    case TileType.Grass:
                        isWalkable = true;
                        break;

                    case TileType.Settlement:
                        isWalkable = true;
                        break;
                    case TileType.Empty:
                        isWalkable = false;
                        break;
                    case TileType.Dirt:
                        isWalkable = true;
                        break;
                }
                break;
        }
        return isWalkable;
    }
}
