using Creatures;
using UnityEngine;

/// The state in which settlers try to get back to the settlement
/// after any action that warrants it, e.g. completing a hunt or gathering resources.
public class ReturningState : BehaviourState
{

    /// GameObject the settler wants to return to. At current implementation either a hut or settlement.
    GameObject target;

    /// Uses standard BehaviourState constructor without changes.
    /// Parameters:
    /// settlerbehaviour - The SettlerBehaviour this state is attached to.
    /// grid - Grid that the Tilemaps are on used for position calculations.
    public ReturningState(SettlerBehaviour settlerbehaviour, Grid grid) : base(settlerbehaviour, grid)
    {

    }

    /// Finds position of target Hut or Settlement(if no Hut assigned) in grid space.
    protected override void FindTargetPos() {
        if (target == null)
        {
            Hut hut = settlerbehaviour.GetSettler().GetHome();
            if(target == null)
            {
                target = GameObject.FindAnyObjectByType<Settlement>().gameObject;
            }
            else
            {
                target = hut.gameObject;
            }
        }
        if (target != null)
        {
            targetpos = grid.WorldToCell(target.transform.position);
        }
    }

    /// Switches to new State depending on SettlerBehaviour's job once destination is reached.
    protected override void Act() {
        Settlement settlement = GameObject.FindAnyObjectByType<Settlement>();
        if (gridposition == targetpos && settlement!= null)
        {
            switch (settlerbehaviour.GetJob())
            {
                case Job.None:
                    RestingState state = new RestingState(settlerbehaviour, grid);
                    settlerbehaviour.TransitionState(state);
                    break;
                case Job.Hunter:
                    HuntingState huntingState = new HuntingState(settlerbehaviour, grid);
                    settlerbehaviour.TransitionState(huntingState); 
                    break;
                case Job.Gatherer:
                    GatheringState gatheringState = new GatheringState(settlerbehaviour, grid);
                    settlerbehaviour.TransitionState(gatheringState);
                    break;
            }
        }
    }

    /// Sets targeted GameObject to null so a new target can be chosen.
    public override void ResetTarget()
    {
        target = null;
    }
}
