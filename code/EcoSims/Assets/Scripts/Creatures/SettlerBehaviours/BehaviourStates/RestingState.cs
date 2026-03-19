using Creatures;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// State that SettlerBehaviour goes in when assigned no job.
/// Wanders randomly.
public class RestingState : BehaviourState
{

    /// Uses standard BehaviourState constructor without changes.
    /// Parameters:
    /// settlerbehaviour - The SettlerBehaviour this state is attached to.
    /// grid - Grid that the Tilemaps are on used for position calculations.
    public RestingState(SettlerBehaviour settlerbehaviour, Grid grid) : base(settlerbehaviour, grid)
    {

    }

    /// Chooses a random tile within vicinity to go towards.
    protected override void FindTargetPos()
    {
        if(targetpos == gridposition)
        {
            Vector3Int position = grid.WorldToCell(settlerbehaviour.transform.position);
            position += new Vector3Int(Random.Range(-2, 2), Random.Range(-2, 2));
            if(GameObject.FindAnyObjectByType<TileManager>().GetTileType(position) != TileType.Empty)
            {
                targetpos = position;
            }
        }
    }

    /// Does not do anything in RestingState.
    protected override void Act()
    {        
    }

    /// Does not do anything in RestingState.
    public override void ResetTarget()
    {
    }
}
