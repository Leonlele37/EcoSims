using UnityEngine;
using System.Collections.Generic;

[CreateAssetMenu(fileName = "SettlerConfig", menuName = "Ecosystem/SettlerConfig")]

/// Data container that represents Settler
public class SettlerConfig : ScriptableObject
{
    [Header("Basic Parameters")]
    ///What the species is called
    public string speciesName = "Settler";
    ///How fast the Settler can move.
    public float movementSpeed = 2.0f;
    /// How quickly Settler's currentHunger drains per second
    public float hungerRate = 3f;
    /// At which currentHunger value Settler starts to eat.
    public float hungerThreshold = 60f;
    /// Maximum amount of currentHunger Settler can have.
    public float maxHunger = 100f;

    [Header("Reproduction")]
    /// Amount of seconds needed to instantiate new Settler
    public float reproductionCooldown = 30f;

    [Header("Prefab")]
    /// Prefabricated object used to instantiate Settlers
    public GameObject settlerPrefab;
}