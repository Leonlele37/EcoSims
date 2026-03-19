using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;
using Creatures;

/// Spawns the settlement, huts and settlers specified in settlementConfig on a given map
public class SettlementSpawner : MonoBehaviour
{
    private const int SETTLEMENT_STARTING_RADIUS = 3;

    [SerializeField]
    private Settlement settlementPrefab;
    [SerializeField]
    private Hut hutPrefab;
    [SerializeField]
    private Settler settlerPrefab;
    [SerializeField]
    private ScoreCounter scoreCounterPrefab;

    [SerializeField]
    private SettlementConfig defaultSettlementConfig;
    [SerializeField]
    private SettlerConfig defaultSettlerConfig;

    private SettlementConfig settlementConfig;
    private SettlerConfig settlerConfig;

    private TileManager tileManager;
    private Tilemap tilemap;



    // Start is called before the first frame update
    void Start()
    {
        HandleErrors();

        tilemap.CompressBounds();
        BoundsInt bounds = tilemap.cellBounds;

        EcosystemTile startingTile = null;
        Vector3Int startingTilePosition = new Vector3Int(10, 10);
        while(startingTile == null)
        {
            startingTilePosition = new Vector3Int(Random.Range(bounds.min.x + SETTLEMENT_STARTING_RADIUS, bounds.max.x - SETTLEMENT_STARTING_RADIUS), Random.Range(bounds.min.y + SETTLEMENT_STARTING_RADIUS, bounds.max.y + SETTLEMENT_STARTING_RADIUS));
            if(tileManager.GetTileType(startingTilePosition) != TileType.Empty)
            {
                startingTile = (EcosystemTile) tilemap.GetTile(startingTilePosition);
            }
        }

        Settlement settlement = GenerateSettlement(startingTilePosition);


        Instantiate(scoreCounterPrefab);
        FindAnyObjectByType<ScoreCounter>().SetSettlement(settlement);

        GenerateHuts(startingTilePosition, settlementConfig.startingHuts);
        StartCoroutine(GenerateSettlers(startingTilePosition, settlementConfig.startingSettlers));


       
    }

    private Settlement GenerateSettlement(Vector3Int startingPosition)
    {        
        Settlement settlement = Instantiate(settlementPrefab);
        settlement.transform.position = tilemap.CellToWorld(startingPosition);
        settlement.AddConstructionMaterial(settlementConfig.startingHuts * settlementConfig.requiredMaterial + settlementConfig.startingBuildingMaterial);
        settlement.AddFood(settlementConfig.startingFood);
        return settlement;
    }

    private void GenerateHuts(Vector3Int startingPosition, int numberOfHuts)
    {
        Vector3Int currentPosition;
        List<Vector3Int> eligiblePositions = new List<Vector3Int>();
        for(int i = -SETTLEMENT_STARTING_RADIUS; i < SETTLEMENT_STARTING_RADIUS; i++)
        {
            for(int j = -SETTLEMENT_STARTING_RADIUS; j < SETTLEMENT_STARTING_RADIUS; j++)
            {
                currentPosition = new Vector3Int(startingPosition.x+i, startingPosition.y+j);
                if (tileManager.GetTileType(currentPosition) != TileType.Empty)
                {
                    eligiblePositions.Add(currentPosition);
                }
            }
        }

        for(int i = 0; i<numberOfHuts; i++)
        {
            int randomPosition = Random.Range(0, eligiblePositions.Count-1);
            Hut hut = Instantiate(hutPrefab);
            hut.transform.position = tilemap.CellToWorld(eligiblePositions[randomPosition]);
            eligiblePositions.RemoveAt(randomPosition);
        }
    }

    private IEnumerator GenerateSettlers(Vector3Int startingPosition, int numberOfSettlers)
    {
        yield return WaitForFrames(1);
        Settler settler;
        for (int i = 0; i < numberOfSettlers; i++)
        {
            settler = Instantiate(settlerPrefab);
            settler.config = settlerConfig;
            settler.transform.position = startingPosition + new Vector3(0.5f,0.5f,0.5f);
        }
    }

    private void HandleErrors()
    {
        tileManager = TileManager.Instance;
        if (tileManager == null)
        {
            Debug.LogError("SettlementSpawner couldn't find the TileManager.", this);
            return;
        }

        tilemap = tileManager.GroundTilemap;
        if (tilemap == null)
        {
            Debug.LogError("SettlementSpawner couldn't find the Tilemap.", this);
            return;
        }

        if (settlementPrefab == null || hutPrefab == null || settlerPrefab == null)
        {
            Debug.LogError("At least one prefab in SettlementSpawner is unassigned.", this);
            return;
        }

        settlementConfig = FindAnyObjectByType<GameSettings>().settlementConfig;
        if (settlementConfig == null)
        {
            Debug.LogWarning("[SettlementSpawner: No settlement configs received! Using default config.", this);
            settlementConfig = defaultSettlementConfig;
        }

        settlerConfig = FindAnyObjectByType<GameSettings>().settlerConfig;
        if (settlerConfig == null)
        {
            Debug.LogWarning("[SettlementSpawner: No settler configs received! Using default config.", this);
            settlerConfig = defaultSettlerConfig;
        }

    }

    /// Waits for the specified amount of frames
    public static IEnumerator WaitForFrames(int frameCount)
    {
        while (frameCount > 0)
        {
            frameCount--;
            yield return null;
        }
    }
}
