using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;
using System.Linq;


/// Controls the movement and targeting behaviour of animal agents, as well as their biological functions.
public class Animal : MonoBehaviour
{
    [Header("Config")]
    /// Represents common stats among one species of animals.
    public SpeciesConfig config;

    /// References to other objects in the scene
    private Tilemap groundTilemap;
    private Vector3Int currentCell;
    private AStarMovement aStar;

    // Lifecycle
    private float age = 0f;
    private float hunger = 0f;
    private float reproductionTimer = 0f;
    
    private float decisionInterval = 0.2f;
    private float decisionTimer = 0f;

    private void Start()
    {
        aStar = GetComponent<AStarMovement>();
        if (aStar == null)
            aStar = gameObject.AddComponent<AStarMovement>();
        aStar.SetMovementSpeed(config.speed);
        aStar.SetCreatureType(CreatureType.Animal);

        groundTilemap = TileManager.Instance.GroundTilemap;
        currentCell = groundTilemap.WorldToCell(transform.position);
        transform.position = groundTilemap.CellToWorld(currentCell) + new Vector3(0.5f, 0.5f, -1f);

        gameObject.tag = "Animal";
        var sr = GetComponent<SpriteRenderer>();
        if (sr != null)
        {
            var allIcons = Resources.LoadAll<Sprite>("AnimalIcons");
            Sprite correctSprite = null;
            if (!string.IsNullOrEmpty(config.iconName))
                correctSprite = allIcons.FirstOrDefault(s => s.name == config.iconName);
            
            if (correctSprite == null && config.icon != null)
                correctSprite = config.icon;

            if (correctSprite != null)
                sr.sprite = correctSprite;
        }

        SimulationManager.Instance.RegisterBirth(config);
        TileManager.Instance.OccupyCell(currentCell);
        reproductionTimer -= Random.Range(0f, 4f);
    }

    private void Update()
    {
        float dt = Time.deltaTime;
        age += dt;
        hunger += config.hungerRate * dt;
        reproductionTimer += dt;
        
        decisionTimer -= dt;
        if (decisionTimer > 0f)
            return;
        decisionTimer = decisionInterval;

        currentCell = groundTilemap.WorldToCell(transform.position);

        if (age >= config.maxAge)
        {
            Debug.Log($"{config.speciesName} starb an Alter nach {age:F1} Sekunden.");
            SimulationManager.Instance.RegisterDeath(config);
            TileManager.Instance.VacateCell(currentCell);
            Destroy(gameObject);
            return;
        }
        if (hunger >= config.maxHunger)
        {
            Debug.Log($"{config.speciesName} starb an Hunger nach {age:F1} Sekunden (Hunger: {hunger:F2}/{config.maxHunger}).");
            SimulationManager.Instance.RegisterDeath(config);
            TileManager.Instance.VacateCell(currentCell);
            Destroy(gameObject);
            return;
        }
        if (!config.isPredator && IsPredatorNearby(5f))
        {
            FleeFromPredator();
            return;
        }
        if (reproductionTimer >= config.reproductionCooldown)
        {
            if (SimulationManager.Instance.RegisterBirth(config))
            {
                reproductionTimer = 0f;
                var babyGO = Instantiate(gameObject, transform.position, Quaternion.identity);
                var baby = babyGO.GetComponent<Animal>();
                baby.config = config;
            }
        }

        bool didAction = false;

        if (hunger >= config.hungerThreshold)
        {
            if (config.isPredator)
            {
                if (TryHunt())
                {
                    hunger = 0f;
                    didAction = true;
                }
            }
            else
            {
                if (TileManager.Instance.ConsumeTile(currentCell))
                {
                    hunger = 0f;
                    didAction = true;
                    bool moved = WanderRandomly();
                    if (!moved)
                    {
                    }
                    return;
                }
            }
        }

        if (!didAction && !aStar.IsMoving())
        {
            WanderRandomly();
        }
    }

    private bool TryHunt()
    {
        if (config.preyTargets == null || config.preyTargets.Count == 0)
            return false;

        Animal bestPrey = null;
        float bestDist = float.MaxValue;

        foreach (var obj in GameObject.FindGameObjectsWithTag("Animal"))
        {
            if (obj == gameObject) continue;
            var other = obj.GetComponent<Animal>();
            if (other == null || !config.preyTargets.Contains(other.config))
                continue;

            var preyCell = groundTilemap.WorldToCell(other.transform.position);
            float d = Vector3Int.Distance(currentCell, preyCell);
            if (d <= config.visionRange && d < bestDist)
            {
                bestDist = d;
                bestPrey = other;
            }
        }

        if (bestPrey != null)
        {
            var preyCell = groundTilemap.WorldToCell(bestPrey.transform.position);
            if (preyCell == currentCell)
            {
                SimulationManager.Instance.RegisterDeath(bestPrey.config);
                TileManager.Instance.VacateCell(preyCell);
                Destroy(bestPrey.gameObject);
                return true;
            }
            aStar.GenerateNewPath(preyCell);
            return true;
        }

        return false;
    }

    private bool TryFindFood()
    {
        Vector3Int bestTarget = currentCell;
        float bestDist = float.MaxValue;
        bool found = false;

        int range = Mathf.RoundToInt(config.visionRange);
        for (int dx = -range; dx <= range; dx++)
        {
            for (int dy = -range; dy <= range; dy++)
            {
                var offset = new Vector3Int(dx, dy, 0);
                var targetCell = currentCell + offset;

                if (TileManager.Instance.IsConsumableGrass(targetCell) &&
                    !TileManager.Instance.IsOccupied(targetCell) &&
                    !IsHutNearby(targetCell, 4f))
                {
                    float dist = Vector3Int.Distance(currentCell, targetCell);
                    if (dist < bestDist)
                    {
                        bestDist = dist;
                        bestTarget = targetCell;
                        found = true;
                    }
                }
            }
        }

        if (found)
        {
            aStar.GenerateNewPath(bestTarget);
            return true;
        }

        return false;
    }

    private bool WanderRandomly()
    {
        var dirs = new List<Vector3Int>
        {
            Vector3Int.right, Vector3Int.left,
            Vector3Int.up,    Vector3Int.down
        };
        for (int i = 0; i < dirs.Count; i++)
        {
            int r = Random.Range(i, dirs.Count);
            (dirs[i], dirs[r]) = (dirs[r], dirs[i]);
        }

        foreach (var d in dirs)
        {
            var cand = currentCell + d;
            var type = TileManager.Instance.GetTileType(cand);
            if ((type == TileType.Grass || type == TileType.Dirt)
                && !TileManager.Instance.IsOccupied(cand)
                && !IsHutNearby(cand, 4f))
            {
                aStar.GenerateNewPath(cand);
                return true;  
            }
        }
        return false; 
    }
    private bool IsPredatorNearby(float fearRange = 3f) 
    {
        foreach (var obj in GameObject.FindGameObjectsWithTag("Animal"))
        {
            if (obj == gameObject) continue;
            var other = obj.GetComponent<Animal>();
            if (other != null && other.config.isPredator)
            {
                float dist = Vector3.Distance(transform.position, other.transform.position);
                if (dist <= fearRange)
                    return true;
            }
        }
        return false;
    }
    private void FleeFromPredator()
    {
        Animal nearestPredator = null;
        float bestDist = float.MaxValue;
        foreach (var obj in GameObject.FindGameObjectsWithTag("Animal"))
        {
            if (obj == gameObject) continue;
            var other = obj.GetComponent<Animal>();
            if (other != null && other.config.isPredator)
            {
                float dist = Vector3.Distance(transform.position, other.transform.position);
                if (dist < bestDist)
                {
                    bestDist = dist;
                    nearestPredator = other;
                }
            }
        }
        if (nearestPredator != null)
        {
            Vector3 awayDir = (transform.position - nearestPredator.transform.position).normalized;
            Vector3Int cellDir = new Vector3Int(
                Mathf.RoundToInt(awayDir.x),
                Mathf.RoundToInt(awayDir.y),
                0
            );
            var targetCell = currentCell + cellDir;
            if ((TileManager.Instance.GetTileType(targetCell) == TileType.Grass || TileManager.Instance.GetTileType(targetCell) == TileType.Dirt)
                && !TileManager.Instance.IsOccupied(targetCell)
                && !IsHutNearby(targetCell, 4f))
            {
                aStar.GenerateNewPath(targetCell);
            }
            else
            {
                WanderRandomly();
            }
        }
    }
    private bool IsHutNearby(Vector3Int cell, float range = 4f)
    {
        foreach (var hut in GameObject.FindObjectsOfType<Hut>())
        {
            Vector3Int hutCell = groundTilemap.WorldToCell(hut.transform.position);
            if (Vector3Int.Distance(cell, hutCell) <= range)
                return true;
        }
        return false;
    }
}
