// Assets/Scripts/Behaviour/HuntingState.cs
using Creatures;
using UnityEngine;


/// The state in which settlers try to reach their designated hunting target
/// Upon completion, the state switches to ReturningState.
public class HuntingState : BehaviourState
{
    /// Amount of food that is gained when successfully hunting an animal.
    private const int ADDED_FOOD_FROM_HUNTING = 2;
    /// Animal instance that the settler wants to hunt.
    private Animal target;

    /// Uses standard BehaviourState constructor without changes.
    /// Parameters:
    /// settlerbehaviour - The SettlerBehaviour this state is attached to.
    /// grid - Grid that the Tilemaps are on used for position calculations.
    public HuntingState(SettlerBehaviour settlerbehaviour, Grid grid) : base(settlerbehaviour, grid)
    {
        
    }

    /// Finds target position of animal of target type(prey or predator) in range, takes random target if there is none in range.
    protected override void FindTargetPos() {
        if (target == null)
        {
            Collider[] colliders = Physics.OverlapSphere(settlerbehaviour.transform.position, 15f);
            if (colliders != null)
            {
                foreach (Collider collider in colliders)
                {
                    Animal animal = collider.GetComponent<Animal>();
                    if (animal != null)
                    {
                        if (animal.config.isPredator == SettlerBehaviour.GetHuntingTargetIsPredator())
                        {
                            Debug.Log(animal + "new target");
                            target = animal;
                            return;
                        }
                    }
                }
            }
            Animal[] targets = (Animal[])GameObject.FindObjectsByType(typeof(Animal), FindObjectsSortMode.None);
            foreach (Animal animal in targets)
            {
                if (animal.config.isPredator == SettlerBehaviour.GetHuntingTargetIsPredator())
                {
                    target = animal;
                    break;
                }
            }
        }
            if (target != null)
        {
            targetpos = grid.WorldToCell(target.transform.position);
        }
    }

    /// Checks to see if there's an animal of the targeted type in range and if it is, kills it and adds food to the settlement.
    protected override void Act()
    {
        Collider2D target = Physics2D.OverlapCircle(settlerbehaviour.transform.position, 1.0f, LayerMask.GetMask("Default"));

        if (target != null)
        {
            Animal animal = target.transform.GetComponent<Animal>();
            if (animal != null && SettlerBehaviour.GetHuntingTargetIsPredator() == animal.config.isPredator)
            {
                if (animal.config.isPredator)
                {
                    float survivalRoll = Random.Range(0f, 100f);
                    if(survivalRoll > animal.config.danger)
                    {
                        FinishHunt(animal);
                    }
                    else
                    {
                        settlerbehaviour.GetSettler().Die();
                    }
                }
                else
                {
                    FinishHunt(animal);
                }
            }
        }
    }

    /// Adds hunted food to settlement and switches to ReturningState
    /// Parameters:
    /// animal - Animal within range
    private void FinishHunt(Animal animal)
    {
        Object.Destroy(animal.gameObject);
        Settlement settlement = GameObject.FindAnyObjectByType<Settlement>();
        if (settlement != null)
            settlement.AddFood(ADDED_FOOD_FROM_HUNTING);
        BehaviourState state = new ReturningState(settlerbehaviour, grid);
        settlerbehaviour.TransitionState(state);
    }

    /// Resets target GameObject to search for a different target.
    public override void ResetTarget()
    {
        target = null;
    }
}
