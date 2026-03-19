using Creatures;
using System.Collections.Generic;
using UnityEngine;

/// The type of jobs settlers can have
public enum Job
{
    None,
    Hunter,
    Gatherer
}
/// Manages settlement resources and settler jobs
public class Settlement : MonoBehaviour
{
    private static Settlement instance;

    private int inhabitantsMax;
    private int inhabitantsCurrent;
    [SerializeField]
    private int foodCurrent;
    [SerializeField]
    private int constructionMaterialCurrent;

    //Tiles that are designated to be gathered
    private List<Vector3Int> gatheringTilePositions = new List<Vector3Int>();
    private List<Vector3Int> gatheringTilePositionsBeingGathered = new List<Vector3Int>();

    private List<Hut> huts = new List<Hut>();
    private List<Settler> settlers = new List<Settler>();
    private List<Settler> hunters = new List<Settler>();
    private List<Settler> gatherers = new List<Settler>();

    private SimulationUIController ui;

    private void Awake()
    {
        if (instance == null)
            instance = this;
        else
        { 
            DestroyImmediate(this);
            return;
        }
        ui = FindAnyObjectByType<SimulationUIController>();
    }

    #region Food
    /// Adds food to settlement storage.
    /// Parameters:
    /// quantity - Amount of food added
    public void AddFood(int quantity)
    {
        foodCurrent += quantity;
        ui.UpdateFoodCounter(foodCurrent);
    }

    /// Returns either requested quantity of food or - if too much is requested - returns the rest of the food.
    /// Parameters:
    /// quantity - amount of food being requested
    public int RemoveFood(int quantity)
    {
        if (quantity > foodCurrent)
        {
            quantity = foodCurrent;
            foodCurrent = 0;
        }
        else {
            foodCurrent -= quantity;

        }
        ui.UpdateFoodCounter(foodCurrent);
        return quantity;
    }
    #endregion Food

    #region Inhabitants
    /// Returns if there is space left for a settler to be added to the settlement.
    /// Parameters:
    /// settler - The settler that you're trying to add
    public bool TryAddingPerson(Settler settler)
    {
        if (inhabitantsCurrent >= inhabitantsMax)
        {
            return false;
        }
        else
        {
            inhabitantsCurrent++;
            settlers.Add(settler);
            return true;
        }
    }

    /// Removes a given settler from the job lists
    /// Parameters:
    /// settler - The settler that you're removing.
    public bool RemovePerson(Settler settler)
    {
        settlers.Remove(settler);
        hunters.Remove(settler);
        gatherers.Remove(settler);
        inhabitantsCurrent--;
        if (inhabitantsCurrent <= 0)
        {
            inhabitantsCurrent = 0;
            Debug.Log("There's no person left in the settlement");
            return false;
        }
        else
        {
            return settlers.Remove(settler);
        }
    }

    /// Returns a hut that isn't already full
    public Hut FindHome()
    {
        Hut ret = null;
        foreach (var hut in huts)
        {
            if (!hut.IsFull())
            {
                ret = hut;
                ret.IncreaseInhabitants();
                break;
            }
        }
        return ret;
    }
    #endregion Inhabitants

    #region Jobs

    /// Returns whether a settler was successfully given a new job
    /// Parameters:
    /// previousJob - Type of job you want to remove a settler from
    /// newJob - Type of job you want to give to a settler
    public bool GiveJobToSettler(Job previousJob, Job newJob)
    {
        List<Settler> fromList = null;
        List<Settler> toList = null;

        fromList = GetJobList(previousJob);
        toList = GetJobList(newJob);

        if (fromList != null && toList != null && fromList.Count != 0)
        {
            Settler currentSettler = fromList[0];
            SettlerBehaviour settlerBehaviour = currentSettler.GetComponent<SettlerBehaviour>();
            Grid grid = FindAnyObjectByType<Grid>();

            if (settlerBehaviour != null && grid != null)
            {
                switch (newJob)
                {
                    case Job.None:
                        ReturningState returningState = new ReturningState(settlerBehaviour, grid);
                        settlerBehaviour.TransitionState(returningState);
                        break;
                    case Job.Hunter:
                        HuntingState huntingState = new HuntingState(settlerBehaviour, grid);
                        settlerBehaviour.TransitionState(huntingState);
                        break;
                    case Job.Gatherer:
                        GatheringState gatheringState = new GatheringState(settlerBehaviour, grid);
                        settlerBehaviour.TransitionState(gatheringState);
                        break;
                    default:
                        Debug.Log("Settlement couldn't assign new Job");
                        return false;
                }
                settlerBehaviour.SetJob(newJob);
            }
            else
            {
                Debug.Log("Settlement couldn't find SettlerBehaviour or Grid");
                return false;
            }
            toList.Add(currentSettler);
            fromList.RemoveAt(0);
            UpdateUIJobCount();
            return true;
        }
        else
        {
            return false;
        }
    }

    private List<Settler> GetJobList(Job job)
    {
        List<Settler> ret = new List<Settler>();
        switch (job)
        {
            case Job.None:
                ret = settlers;
                break;

            case Job.Hunter:
                ret = hunters;
                break;

            case Job.Gatherer:
                ret = gatherers;
                break;
            default:
                Debug.Log("Settlement couldn't recognize old Job of Settler");
                break;
        }

        return ret;
    }

    /// Returns whether you successfully are allowed to gather this gather tile
    /// Parameters:
    /// targetpos - Position in grid space where the targeted tile is located
    public bool RequestGatherTile(out Vector3Int targetpos)
    {
        if (gatheringTilePositions.Count > 0)
        {
            targetpos = gatheringTilePositions[0];
            RemoveGatheringTile(targetpos);
            return true;
        }
        targetpos = new Vector3Int(0, 0);
        return false;
    }

    ///Returns whether gathering tile has been successfully added to list of tiles settlers can gather.
    ///Parameters:
    ///targetpos - Position in grid space where the targeted tile is located
    public bool TryAddingGatheringTile(Vector3Int targetpos)
    {
        TileManager tileManager = FindAnyObjectByType<TileManager>();
        if (tileManager != null)
        {
            if (tileManager.GetTileType(targetpos) == TileType.Grass && !gatheringTilePositions.Contains(targetpos))
            {
                gatheringTilePositions.Add(targetpos);
                return true;
            }
        }
        return false;
    }

    /// Removes tile from list of tiles that are allowed to be gathered
    /// Parameters:
    /// targetpos - Position in grid space where the targeted tile is located
    public void RemoveGatheringTile(Vector3Int targetpos)
    {
        gatheringTilePositions.Remove(targetpos);
        gatheringTilePositionsBeingGathered.Remove(targetpos);
        foreach(var gatherer in gatherers)
        {
            BehaviourState state = gatherer.GetComponent<SettlerBehaviour>().GetState();
            if (state.GetTargetPos() == targetpos)
            {
                state.ResetTarget();
            }
        }
    }
    #endregion

    #region Construction/Buildings
    /// Adds construction material to the settlement
    /// Parameters:
    /// quantity - Amount of construction material being added.
    public void AddConstructionMaterial(int quantity)
    {
        constructionMaterialCurrent += quantity;
        ui.UpdateBuildingMaterialCounter(constructionMaterialCurrent);
    }

    /// Removes construction material to the settlement
    /// Parameters:
    /// quantity - Amount of construction material being removed.
    public void RemoveConstructionMaterial(int quantity)
    {
        constructionMaterialCurrent -= quantity;
        ui.UpdateBuildingMaterialCounter(constructionMaterialCurrent);
    }

    /// Adds hut to settlement and increases the settlement's max capacity
    /// Parameters:
    /// hut - New hut being added
    public void AddHousing(Hut hut)
    {
        huts.Add(hut);
        inhabitantsMax += hut.GetInhabitantsMax();
    }

    /// Removes hut from settlement and decreases the settlement's max capacity
    public void RemoveHousing(Hut hut)
    {
        inhabitantsMax -= hut.GetInhabitantsMax();
        huts.Remove(hut);
    }
    #endregion Construction/Buildings

    #region UI Connection
    /// Sends the UI a request to update its settler count in all jobs
    private void UpdateUIJobCount()
    {
        ui.UpdateSettlerCount();
    }
    #endregion

    #region Getters/Setters
    /// Returns how many settlers are doing a specified job
    /// Parameters:
    /// job - The job you're trying to request the number of settlers from
    public int GetJobCount(Job job)
    {
        int ret = -1;
        switch (job)
        {
            case Job.None:
                ret = settlers.Count;
                break;
            case Job.Hunter:
                ret = hunters.Count;
                break;
            case Job.Gatherer:
                ret = gatherers.Count;
                break;
            default:
                ret = -1;
                break;
        }
        return ret;
    }

    /// Returns amount of construction material being stored
    public int GetConstructionMaterial()
    {
        return constructionMaterialCurrent;
    }

    /// Returns amount of total settlers
    public int GetSettlerCount()
    {
        int ret = settlers.Count + hunters.Count + gatherers.Count;
        return ret;
    }

    /// Returns whether the settlement has reached max capacity
    public bool isFull()
    {
        if (inhabitantsCurrent >= inhabitantsMax) return true;
        return false;
    }


    #endregion Getters/Setters
}
