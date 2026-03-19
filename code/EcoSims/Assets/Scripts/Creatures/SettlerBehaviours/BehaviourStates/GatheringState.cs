using Creatures;
using UnityEngine;

/// The state in which settlers try to reach their designated gathering target
/// and if they're in range, they gather. Upon completion, the state switches to ReturningState
/// so they can walk back to the settlement.
public class GatheringState : BehaviourState
{
    /// Number of construction material returned to settlement upon gathering
    private const int NUMBER_OF_GATHERED_CONSTRUCTIONMATERIAL = 2;
    /// Whether the target position is a walkable tile
    private bool isTargetPosInvalid = true;

    /// Uses standard BehaviourState constructor without changes.
    /// Parameters:
    /// settlerbehaviour - The SettlerBehaviour this state is attached to.
    /// grid - Grid that the Tilemaps are on used for position calculations.
    public GatheringState(SettlerBehaviour settlerbehaviour, Grid grid) : base(settlerbehaviour, grid)
    {

    }

    /// Looks into Settlement's list of targeted gathering tiles and chooses it as target if there is one.
    protected override void FindTargetPos()
    {
        Settlement settlement = GameObject.FindAnyObjectByType<Settlement>();
        if (settlement != null && isTargetPosInvalid) 
        {
            Vector3Int tentativeTarget;
            if(settlement.RequestGatherTile(out tentativeTarget))
            {
                targetpos = tentativeTarget;
                isTargetPosInvalid = false;
            }
            else
            {
                ResetTarget();
            }
        }
    }

    /// Gathers the tile when in range.
    protected override void Act() 
    {
        if (targetpos == gridposition && !isTargetPosInvalid)
        {
            GameObject.FindAnyObjectByType<TileManager>().ReplaceTile(targetpos, TileType.Dirt);
            Settlement settlement = GameObject.FindAnyObjectByType<Settlement>();
            settlement.AddConstructionMaterial(NUMBER_OF_GATHERED_CONSTRUCTIONMATERIAL);
            GameObject.FindAnyObjectByType<GridController>().RemoveTile(targetpos);
            BehaviourState state = new ReturningState(settlerbehaviour, grid);
            settlerbehaviour.TransitionState(state);
        }
    }

    /// Sets GatheringState's target to invalid so it can search for a different gathering tile.
    public override void ResetTarget()
    {
        targetpos = gridposition;
        isTargetPosInvalid = true;
    }
}
