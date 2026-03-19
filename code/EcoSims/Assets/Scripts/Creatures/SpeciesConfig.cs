using UnityEngine;
using System.Collections.Generic;

[CreateAssetMenu(fileName = "NewSpecies", menuName = "Ecosystem/SpeciesConfig")]

/// Data container that holds parameters used in Animal to define one species of Animal.
public class SpeciesConfig : ScriptableObject
{
    [Header("Basic Parameters")]
    /// What the species is called
    public string speciesName = "New Species";
    /// How many units the species moves per second
    public float speed = 1.0f;
    /// How fast the species currentHunger drains
    public float hungerRate = 0.1f;
    /// At which currentHunger value the species starts eating.
    public float hungerThreshold = 1.0f;
    /// How much food the species can store
    public float maxHunger = 2.0f;
    /// How many seconds the species can live.
    public float maxAge = 90f;
    /// Number of world units the species can see.
    public float visionRange = 15f;

    [Header("Reproduction")]
    /// How many seconds it takes for the species to reproduce
    public float reproductionCooldown = 10f;
    /// Amount of food the species has to hold in order to give birth.
    public float reproductionHungerThreshold = 1.5f;

    [Header("Predator-Prey")]
    /// Describes if the species is predatorial.
    public bool isPredator = false;
    [Range(0f, 100f)]
    /// Chance a Settler will die trying to hunt this species.
    /// The chance is represented by a value between 0 and 100.
    public float danger = 0f;
    /// List that contains which animal species are suitable prey.
    public List<SpeciesConfig> preyTargets;
    

    [Header("Prefab")]
    /// Generic prefab to Instantiate new animals
    public GameObject animalPrefab;
    
    [Header("Visual")]
    /// Sprite image that represents the animal within the world.
    public Sprite icon;

    /// Name of the sprite image attached to species
    public string iconName;
}