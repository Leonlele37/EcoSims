using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// Adds maximum capacity to settlements, gives settlers a return point and consumes construction material upon instantiation
public class Hut : MonoBehaviour
{
    private static Settlement settlement;
    private static int requiredMaterial = 2;

    [SerializeField]
    private int inhabitantsMax = 3;
    private int inhabitantsCurrent;

    // Start is called before the first frame update
    void Start()
    {
        //Checks if there's an instance of settlement to assign the hut to and prevents building it otherwise.
        settlement = FindFirstObjectByType<Settlement>();
        if (settlement == null)
        {
            Debug.Log("Cannot build this hut because there is no settlement.");
            Destroy(gameObject);
            return;
        }

        if (IsConstructible())
        {
            settlement.RemoveConstructionMaterial(requiredMaterial);
            //Increases the amount of people settlement can hold
            settlement.AddHousing(this);
        }
        else
        {
            Debug.Log("Not enough material to construct hut.");
            Destroy(gameObject);
        }
    }

    /// Increases the amount of settlers living within the hut
    public void IncreaseInhabitants()
    {
        inhabitantsCurrent++;
    }

    /// Returns whether the hut can be constructed
    public static bool IsConstructible()
    {
        if (settlement==null || requiredMaterial > settlement.GetConstructionMaterial())
            return false;
        else
            return true;
    }

    /// Returns whether the hut is at max capacity
    public bool IsFull()
    {
        return inhabitantsCurrent >= inhabitantsMax;
    }

    #region Getters/Setters
    /// Returns how many settlers the hut can hold at maximum
    public int GetInhabitantsMax()
    {
        return inhabitantsMax;
    }

    /// Returns how much material is needed to construct a hut
    public static int GetRequiredMaterial() { 
        return requiredMaterial; 
    }
    #endregion
}
