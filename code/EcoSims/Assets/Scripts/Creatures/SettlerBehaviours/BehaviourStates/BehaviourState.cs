using Creatures;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// The state all other settler-related states have to inherit from.
public abstract class BehaviourState
{
    /// Grid that the Tilemaps are on used for position calculations.
    protected Grid grid;
    /// Position of the current target.
    protected Vector3Int targetpos;
    /// Own position on the grid.
    protected Vector3Int gridposition;
    /// SettlerBehaviour that this state is attached to.
    protected SettlerBehaviour settlerbehaviour;

    /// Constructor for other states to inherit.
    /// Parameters:
    /// settlerbehaviour - The SettlerBehaviour this state is attached to.
    /// grid - Grid that the Tilemaps are on used for position calculations.
    public BehaviourState(SettlerBehaviour settlerbehaviour, Grid grid)
    {
        this.settlerbehaviour = settlerbehaviour;
        this.grid = grid;
        gridposition = grid.WorldToCell(settlerbehaviour.transform.position);
    }

    /// Calls all the actions the current BehaviourState can take and sets updates its position on the grid.
    /// Parameters:
    /// shouldPathBeUpdated - Whether the current path needs to update due to time or the target missing
    public void UpdateState(bool shouldPathBeUpdated)
    {
        if(shouldPathBeUpdated) {
            FindTargetPos();
        }
        gridposition = grid.WorldToCell(settlerbehaviour.transform.position);
        Act();
    }

    /// Finds the tile the targeted object is on
    protected abstract void FindTargetPos();
    /// The action the state that implements it can take. Is also used to switch states on its own if appropriate.
    protected abstract void Act();

    /// Returns the coordinates of the tile in grid space that the BehaviourState has targeted.
    public Vector3Int GetTargetPos()
    {
        return targetpos;
    }

    /// Resets the target of BehaviourState to search for a new one.
    public abstract void ResetTarget();
}
