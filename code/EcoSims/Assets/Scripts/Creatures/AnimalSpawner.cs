// Assets/Scripts/Creatures/AnimalSpawner.cs
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

/// Finds appropriate locations for animals and spawns the specified amount of each species onto the world map at the start of the simulation.
public class AnimalSpawner : MonoBehaviour
{
    [Tooltip("Generic prefab that represents all animals")]
    /// Generic prefab that represents all animals.
    public GameObject genericAnimalPrefab;

    [Tooltip("How many animals are spawned")]
    /// Amount of animals that will be spawned per species.
    public int initialCountPerSpecies = 8;

    /// Tilemap used to search for suitable tiles.
    private Tilemap ground;

    private void Start()
    {
        ground = TileManager.Instance.GroundTilemap;
        if (ground == null)
        {
            Debug.LogError("[AnimalSpawner] GroundTilemap is null!", this);
            return;
        }
        
        var configs = SimulationManager.Instance?.GetSpeciesConfigs();
        if (configs == null || configs.Count == 0)
        {
            Debug.LogError("[AnimalSpawner] No species configs received!", this);
            return;
        }
        
        foreach (var cfg in configs)
        {
            if (cfg.isPredator && (cfg.preyTargets == null || cfg.preyTargets.Count == 0))
            {
                cfg.preyTargets = new List<SpeciesConfig>();
                foreach (var other in configs)
                    if (!other.isPredator)
                        cfg.preyTargets.Add(other);
                Debug.Log($"[AnimalSpawner] Predator '{cfg.speciesName}' will hunt: {string.Join(", ", cfg.preyTargets.ConvertAll(c => c.speciesName))}");
            }
        }
        
        if (genericAnimalPrefab == null)
        {
            Debug.LogError("[AnimalSpawner] genericAnimalPrefab is not assigned!", this);
            return;
        }
        
        BoundsInt bounds = ground.cellBounds;
        
        foreach (var cfg in configs)
        {
            int spawned = 0;
            int attempts = 0;
            while (spawned < initialCountPerSpecies)
            {
                if (attempts++ > 10) break;

                int x = Random.Range(bounds.xMin, bounds.xMax);
                int y = Random.Range(bounds.yMin, bounds.yMax);
                var cell = new Vector3Int(x, y, 0);
                var type = TileManager.Instance.GetTileType(cell);
                
                if (type != TileType.Grass && type != TileType.Dirt)
                    continue;
                
                if (TileManager.Instance.IsOccupied(cell))
                    continue;
                
                Vector3 worldP = ground.CellToWorld(cell) + new Vector3(0.5f, 0.5f, -1f);
                var go = Instantiate(genericAnimalPrefab, worldP, Quaternion.identity);
                var animal = go.GetComponent<Animal>();
                if (animal == null)
                {
                    Debug.LogError("[AnimalSpawner] genericAnimalPrefab has no Animal component!", go);
                    Destroy(go);
                    continue;
                }
                animal.config = cfg;
                spawned++;
                attempts = 0;
            }
        }

        Debug.Log($"[AnimalSpawner] Spawned {initialCountPerSpecies * configs.Count} animals using generic prefab.");
    }
}
