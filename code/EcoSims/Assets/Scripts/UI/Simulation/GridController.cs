using NUnit.Framework.Constraints;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Tilemaps;
using UnityEngine.UIElements;



/// What type of object GridController should place
public enum PlacementMode
{
    None,
    Tile,
    GameObject,
    GatheringSelector
}

/// Handles mouse interaction with the grid in the game world.
/// Provides visual feedback by highlighting tiles on mouse hover and processes click events.
/// Integrates with TileManager to modify the game world based on player interactions.
/// 
/// Adapted from: https://lukashermann.dev/writing/unity-highlight-tile-in-tilemap-on-mousever/
/// 
public class GridController : MonoBehaviour
{
    private Grid grid;
    
    [SerializeField] private Tilemap interactiveMap;
    [SerializeField] private TileBase hoverTile;
    [SerializeField] private TileManager tileManager;

    private PlacementMode placementMode = PlacementMode.None;
    [SerializeField] private TileBase placementTile;
    [SerializeField] private Object placementObject;

    private Vector3Int previousMousePos;

    // Start is called before the first frame update
    void Start() 
    {
        grid = GetComponent<Grid>();
        tileManager = FindAnyObjectByType<TileManager>();
    }
    
    // Update is called once per frame
    void Update() 
    {
        Vector3Int mousePos = GetMousePosition();
        MoveHoverTile(mousePos);
        if (Input.GetMouseButtonDown(0))
        {
            Vector3 worldPos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            Vector3Int cellPos = interactiveMap.WorldToCell(worldPos);
            switch (placementMode)
            {
                case PlacementMode.None: break;

                case PlacementMode.Tile:
                    tileManager.ReplaceTile(cellPos, TileType.Settlement);
                    break;

                case PlacementMode.GameObject:
                    if(tileManager.GetTileType(mousePos)!=TileType.Empty)
                        Instantiate(placementObject, interactiveMap.CellToWorld(cellPos), Quaternion.identity);
                    break;
                case PlacementMode.GatheringSelector:
                    DesignateGatheringTile(cellPos);
                    break;
                    

                default: break;
            }
        }
    }
    
    // Mouse over -> highlight tile
    void MoveHoverTile(Vector3Int mousePos)
    {
        if (!mousePos.Equals(previousMousePos)) 
        {
            if (interactiveMap.GetTile(previousMousePos)==hoverTile) 
            {
                interactiveMap.SetTile(previousMousePos, null); // Remove old hoverTile
            }
            if (interactiveMap.GetTile(mousePos) != placementTile)
            {
                interactiveMap.SetTile(mousePos, hoverTile);
            }
            previousMousePos = mousePos;
        }
    }

    private void DesignateGatheringTile(Vector3Int cellPos)
    {
        Settlement settlement = FindAnyObjectByType<Settlement>();
        if (settlement != null)
        {
            if (interactiveMap.GetTile(cellPos) == placementTile)
            {
                settlement.RemoveGatheringTile(cellPos);
                interactiveMap.SetTile(cellPos, null);
            }
            else
            {

                if (settlement.TryAddingGatheringTile(cellPos))
                {
                    interactiveMap.SetTile(cellPos, placementTile);
                }

            }
        }
    }

    /// Sets tile on the tilemap to null
    /// Parameters:
    /// tilePosition - Position of the tile in grid space
    public void RemoveTile(Vector3Int tilePosition)
    {
        interactiveMap.SetTile(tilePosition, null);
    }

    Vector3Int GetMousePosition () {
        Vector3 mouseWorldPos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        return grid.WorldToCell(mouseWorldPos);
    }

    /// Changes the type of tile displayed on hover
    /// Parameters:
    /// tile - desired tile to change the hoverTile to
    public void SetHoverTile(TileBase tile)
    {
        hoverTile = tile;
    }

    /// Changes the Placement mode
    /// Parameters:
    /// placementMode - desired PlacementMode to change to
    public void SetPlacementMode(PlacementMode placementMode)
    {
        this.placementMode = placementMode;
    }

    /// Changes the object GridController will place while in PlacementMode.GameObject
    /// Parameters:
    /// obj - the desired object to place
    public void SetPlacementObject(Object obj)
    {
        this.placementObject = obj;
    }

}
