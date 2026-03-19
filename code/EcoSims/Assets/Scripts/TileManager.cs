// Assets/Scripts/Managers/TileManager.cs
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;
using UnityEngine.SceneManagement;


/// Generates a random map using Perlin noise, manages grass regrowth timers and tile information
/// Can also change tiles on the tilemap
public class TileManager : MonoBehaviour
{
    /// The sole instance of TileManager
    public static TileManager Instance { get; private set; }

    [Header("Tile Assets (reference-only)")]
    [Tooltip("Tile used for consumable grass")]
    [SerializeField] private EcosystemTile grassTile;
    [Tooltip("Tile used for dirt (walkable, no food)")]
    [SerializeField] private EcosystemTile dirtTile;
    [Tooltip("Tile used for water (non-walkable)")]
    [SerializeField] private EcosystemTile waterTile;
    [Tooltip("Tile used for settlements")]
    [SerializeField] private EcosystemTile settlementTile;
    [Tooltip("Tile used for empty/no-tile state")]
    [SerializeField] private EcosystemTile emptyTile;

    [Header("Procedural Map Settings")]
    [Tooltip("Width of the map in tiles")]
    /// Width of the map in tiles
    public int mapWidth  = 100;
    [Tooltip("Height of the map in tiles")]
    /// Height of the map in tiles
    public int mapHeight = 100;
    [Tooltip("Scale for Perlin noise used in map generation")]
    /// Scale for Perlin noise used in map generation
    public float noiseScale     = 0.1f;
    [Tooltip("Perlin noise threshold below which we place water")]
    /// Perlin noise threshold below which water is placed
    public float waterThreshold = 0.3f;
    [Tooltip("Perlin noise threshold below which we place dirt")]
    /// Perlin noise threshold below which dirt is placed
    public float dirtThreshold  = 0.5f;

    [Header("Grass Regrowth")]
    [Tooltip("Seconds it takes for grass to regrow after being eaten")]
    /// Seconds it takes for grass to regrow
    public float grassRegrowTime = 20f;

    // internal state
    private Tilemap tilemap;
    private bool    mapGenerated    = false;
    private HashSet<Vector3Int> consumableCells = new HashSet<Vector3Int>();
    private HashSet<Vector3Int> occupiedCells    = new HashSet<Vector3Int>();

    private void Awake()
    {
        // Singleton + persist across scenes
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            SceneManager.sceneLoaded += OnSceneLoaded;
        }
        else
        {
            SceneManager.sceneLoaded -= OnSceneLoaded;
            Destroy(gameObject);
        }
    }

    private void OnDestroy()
    {
        if (Instance == this)
            SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    // Called whenever a new scene is loaded
    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (scene.name != "SimulationScene" || mapGenerated)
            return;

        // ─── overwrite parameters from GameSettings ─────────────────
        var gs = GameSettings.Instance;
        mapWidth       = gs.mapSize == GameSettings.MapSize.Small   ? 50
                                                                     : 75;
        mapHeight      = mapWidth;
        noiseScale     = gs.noiseScale;
        waterThreshold = gs.waterThreshold;
        dirtThreshold  = gs.dirtThreshold;
        grassRegrowTime= gs.grassRegrowTime;
        int edgeMargin  = gs.edgeWaterMargin;
        // ─────────────────────────────────────────────────────────────

        // find the Tilemap in the SimulationScene
        tilemap = FindObjectOfType<Tilemap>();
        if (tilemap == null)
        {
            Debug.LogError("[TileManager] No Tilemap found in SimulationScene!");
            return;
        }

        // clear previous state
        consumableCells.Clear();
        occupiedCells.Clear();

        // generate and initialize
        ProceduralGenerateMap(mapWidth, mapHeight);
        InitConsumables();

        mapGenerated = true;
    }


    /// Generates a map of Water, Dirt, and Grass tiles using Perlin noise.
    /// Parameters:
    /// width - map width in tiles
    /// height - map height in tiles
    public void ProceduralGenerateMap(int width, int height)
    {
        if (tilemap == null) return;

        tilemap.ClearAllTiles();
        int m = GameSettings.Instance.edgeWaterMargin;

        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                var pos = new Vector3Int(x, y, 0);
                
                if (x < m || y < m || x >= width - m || y >= height - m)
                {
                    tilemap.SetTile(pos, waterTile);
                    continue;
                }
                
                float n = Mathf.PerlinNoise(x * noiseScale, y * noiseScale);
                if      (n < waterThreshold) tilemap.SetTile(pos, waterTile);
                else if (n < dirtThreshold ) tilemap.SetTile(pos, dirtTile);
                else                          tilemap.SetTile(pos, grassTile);
            }
        }

        tilemap.CompressBounds();
    }


    /// Initializes the set of grass tiles that can be consumed.
    private void InitConsumables()
    {
        if (tilemap == null) return;

        foreach (var pos in tilemap.cellBounds.allPositionsWithin)
        {
            var eco = tilemap.GetTile<EcosystemTile>(pos);
            if (eco != null && eco.tileType == TileType.Grass)
            {
                eco.isConsumable = true;
                eco.Regrow();
                tilemap.RefreshTile(pos);
                consumableCells.Add(pos);
            }
        }
    }

    /// Attempts to consume grass at the given cell.
    /// Returns true if grass was consumed and schedules regrowth.
    /// Parameters:
    /// pos - The position of the tile in grid space
    public bool ConsumeTile(Vector3Int pos)
    {
        if (tilemap == null || !consumableCells.Contains(pos))
            return false;

        var eco = tilemap.GetTile<EcosystemTile>(pos);
        if (eco != null && eco.tileType == TileType.Grass)
        {
            eco.Consume();
            tilemap.RefreshTile(pos);
            consumableCells.Remove(pos);
            StartCoroutine(RegrowGrass(pos));
            return true;
        }

        return false;
    }

    private IEnumerator RegrowGrass(Vector3Int pos)
    {
        yield return new WaitForSeconds(grassRegrowTime);

        consumableCells.Add(pos);
        var eco = tilemap.GetTile<EcosystemTile>(pos);
        if (eco != null && eco.tileType == TileType.Grass)
        {
            eco.Regrow();
            tilemap.RefreshTile(pos);
        }
    }

    /// Marks a cell as occupied (e.g., by an animal or settlement).
    public void OccupyCell(Vector3Int pos)
    {
        occupiedCells.Add(pos);
    }

    /// Marks a previously occupied cell as free again.
    public void VacateCell(Vector3Int pos)
    {
        occupiedCells.Remove(pos);
    }

    /// Returns true if a cell is currently occupied.
    /// Parameters:
    /// pos - Tile position in grid space
    public bool IsOccupied(Vector3Int pos)
    {
        return occupiedCells.Contains(pos);
    }

    /// Replaces the tile at the given position with the specified type.
    /// Parameters:
    /// pos - Tile position in grid space
    /// newType - Type of tile you want to place
    public void ReplaceTile(Vector3Int pos, TileType newType)
    {
        if (tilemap == null) return;

        switch (newType)
        {
            case TileType.Grass:
                tilemap.SetTile(pos, grassTile);
                consumableCells.Add(pos);
                break;
            case TileType.Settlement:
                tilemap.SetTile(pos, settlementTile);
                occupiedCells.Add(pos);
                consumableCells.Remove(pos);
                break;
            case TileType.Empty:
                tilemap.SetTile(pos, emptyTile);
                occupiedCells.Remove(pos);
                consumableCells.Remove(pos);
                break;
            case TileType.Dirt:
                tilemap.SetTile(pos, dirtTile);
                occupiedCells.Add(pos);
                consumableCells.Remove(pos);
                break;
        }

        tilemap.RefreshTile(pos);
    }

    /// Returns the TileType at the given cell.
    /// Parameters:
    /// pos - Tile position in grid space
    public TileType GetTileType(Vector3Int pos)
    {
        if (tilemap == null) return TileType.Empty;
        var t = tilemap.GetTile(pos); // kein Cast
        if      (t == grassTile)      return TileType.Grass;
        if      (t == dirtTile)       return TileType.Dirt;
        if      (t == waterTile)      return TileType.Empty;
        if      (t == settlementTile) return TileType.Settlement;
        return TileType.Empty;
    }

    /// Returns whether the tile on position is edible
    /// Parameters:
    /// pos - position of the tile
    public bool IsConsumableGrass(Vector3Int pos)
    {
        return consumableCells.Contains(pos);
    }

    /// Returns the underlying Tilemap for other scripts.
    public Tilemap GroundTilemap => tilemap;
}
