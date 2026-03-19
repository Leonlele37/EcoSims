// Assets/Scripts/Pathfinding/AStarMovement.cs
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;
using Creatures;

/// Wraps the parameters needed for PathfindingAStar into one script
/// so other scripts only need to know which tiles they move to and
/// what kind of creature they are.
public class AStarMovement : MonoBehaviour
{
    [SerializeField] private Tilemap tilemap;
    [SerializeField] private TileManager tileManager;

    /// Variables for pathfinding
    private PathfindingAStar pathfinding;
    private List<PathNode> path = new List<PathNode>();
    /// Type of creature that is asking for a path in case their walkable tiles differ.
    public CreatureType creatureType;

    /// Movement variables
    private bool isMoving;
    private Vector3 targetpos;
    private float movementSpeed = 3f;

    private void Awake()
    {
        // Ensure references are set before any path calls
        if (tileManager == null)
            tileManager = FindAnyObjectByType<TileManager>();
        if (tilemap == null)
            tilemap = FindFirstObjectByType<Tilemap>();
    }

    private void Start()
    {
        // Determine creature type
        creatureType = GetComponent<Settler>() == null
            ? CreatureType.Animal
            : CreatureType.Settler;
    }

    private void Update()
    {
        TryMoving();
    }

    private void TryMoving()
    {
        if (isMoving)
        {
            transform.position = Vector3.MoveTowards(transform.position, targetpos, movementSpeed * Time.deltaTime);
            if (Vector3.Distance(transform.position, targetpos) < 0.01f)
            {
                transform.position = targetpos;
                isMoving = false;
            }
        }
        else if (path.Count > 0)
        {
            NextStep();
            isMoving = true;
        }
    }

    private void NextStep()
    {
        path.RemoveAt(0);
        if (path.Count == 0)
            return;

        var next = path[0];
        var world = tilemap.CellToWorld(new Vector3Int(next.x, next.y, 0));
        targetpos = tilemap.CellToWorld(new Vector3Int(next.x, next.y, 0)) + new Vector3(0.5f, 0.5f, -1f);
    }

    /// Calculates a new path from the current cell to newTargetCell.
    /// Parameters:
    /// newTargetCell - grid coordinate to move towards
    public bool GenerateNewPath(Vector3Int newTargetCell)
    {
        // Ensure initialization has occurred
        if (tilemap == null || tileManager == null)
            Awake();

        if (pathfinding == null)
            pathfinding = new PathfindingAStar(tilemap, tileManager);

        Vector3Int startCell = tilemap.WorldToCell(transform.position);
        path = pathfinding.FindPath(startCell, newTargetCell, creatureType);
        if(path.Count == 0)
        {
            return false;
        }
        return true;
    }

    /// Sets the movement speed.
    /// Parameters:
    /// speed - Desired movement speed
    public void SetMovementSpeed(float speed) => movementSpeed = speed;


    /// Returns whether it is moving from a tile to a different tile.
    public bool IsMoving() => isMoving;


    /// Returns Tilemap
    public Tilemap GetTilemap() => tilemap;

    /// Sets the creature type for walkability checks.
    /// Parameters:
    /// creatureType - The type of creature (Settler, Animal) that calls this method.
    public void SetCreatureType(CreatureType creatureType)
    {
        this.creatureType = creatureType;
    }
}
