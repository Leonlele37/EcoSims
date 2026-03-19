using UnityEngine;
using UnityEngine.Tilemaps;


/// Types of tile in the simulation
public enum TileType { Grass, Settlement, Empty, Dirt }

[CreateAssetMenu(menuName = "Tiles/EcosystemTile")]
/// Represents a tile in the ecosystem simulation with specific behaviors and states.
/// Handles visual representation and state management for different tile types (Grass, Settlement, Empty).
/// Implements consumable resource logic for tiles that can be consumed and regrow over time.
public class EcosystemTile : Tile
{
    /// Type of tile this tile is
    public TileType tileType;

    [Header("Gras-Tile-Logik")]
    /// Whether the tile can be eaten
    public bool isConsumable = true;
    /// Appearance of the tile after being eaten
    public Sprite consumedSprite;
    /// Sprite of the tile
    [HideInInspector] public Sprite originalSprite;
    
    public override void GetTileData(Vector3Int position, ITilemap tilemap, ref TileData tileData)
    {
        if (originalSprite == null)
            originalSprite = sprite;

        tileData.sprite = isConsumable ? originalSprite : consumedSprite;
        tileData.colliderType = Tile.ColliderType.None;
        tileData.flags = TileFlags.None;
    }
    /// Sets the tile's isConsumable value to false
    public void Consume()
    {
        isConsumable = false;
    }
    /// Sets the tile's isConsumable value to true
    public void Regrow()
    {
        isConsumable = true;
    }
}