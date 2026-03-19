using UnityEngine;

[CreateAssetMenu(fileName = "SettlementConfig", menuName = "Ecosystem/SettlementConfig")]

///Holds data concerning the settlement's starting parameters and hut parameters
public class SettlementConfig : ScriptableObject
{
    [Header("Settlement Parameters")]
    /// Amount of food the settlement starts with
    public int startingFood = 5;
    /// Amount of building material the settlement starts with
    public int startingBuildingMaterial = 2;
    /// Amount of huts the settlement starts with
    public int startingHuts = 1;
    /// Amount of settlers the settlement starts with
    public int startingSettlers = 2;

    [Header("Hut Parameters")]
    /// Amount of settlers that can be added to the settlement per Hut
    public int hutInhabitantsMax = 3;
    /// Amount of building material needed to construct one Hut.
    public int requiredMaterial = 2;
}
