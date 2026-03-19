// Assets/Scripts/Managers/SimulationManager.cs
using System.Collections.Generic;
using UnityEngine;

/// Holds all species configs and manages their alive/dead counters
public class SimulationManager : MonoBehaviour
{
    /// Sole Instance of this component
    public static SimulationManager Instance { get; private set; }

    // Liste der SpeciesConfigs aus dem PreGame-Editor
    private List<SpeciesConfig> speciesConfigs;

    // Zähler für lebende und verstorbene Tiere je SpeciesConfig
    private Dictionary<SpeciesConfig, int> aliveCounts = new Dictionary<SpeciesConfig, int>();
    private Dictionary<SpeciesConfig, int> deadCounts  = new Dictionary<SpeciesConfig, int>();

    /// Maximum number of animals that can be alive per species
    public int maxAlivePerSpecies = 20;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    /// Receives a list of species that are in the simulation
    /// Parameters:
    /// configs - List of different species configs
    public void SetSpeciesConfigs(List<SpeciesConfig> configs)
    {
        speciesConfigs = new List<SpeciesConfig>(configs);

        // Zähler zurücksetzen
        aliveCounts.Clear();
        deadCounts.Clear();

        // Initial: für jede Art 0 Geburten und 0 Tode
        foreach (var cfg in speciesConfigs)
        {
            aliveCounts[cfg] = 0;
            deadCounts[cfg]  = 0;
        }
    }


    /// Returns a list of all the animal species in the simulation
    public List<SpeciesConfig> GetSpeciesConfigs()
    {
        return speciesConfigs;
    }

    /// Returns whether the requested animal could be born
    /// Parameters:
    /// cfg - The config that identifies the animal species
    public bool RegisterBirth(SpeciesConfig cfg)
    {
        if (!aliveCounts.ContainsKey(cfg))
            aliveCounts[cfg] = 0;

        if (aliveCounts[cfg] >= maxAlivePerSpecies)
        {
            return false;
        }

        aliveCounts[cfg]++;
        return true;
    }

    /// Registers the death of an animal of the type of species specified
    /// Parameters:
    /// cfg - The config that identifies the animal species
    public void RegisterDeath(SpeciesConfig cfg)
    {
        if (!deadCounts.ContainsKey(cfg))
            deadCounts[cfg] = 0;
        deadCounts[cfg]++;

        if (aliveCounts.ContainsKey(cfg) && aliveCounts[cfg] > 0)
            aliveCounts[cfg]--;
    }

    /// Returns how many animals of a given species live at the moment
    /// Parameters:
    /// cfg - The config that identifies the animal species
    public int GetAliveCount(SpeciesConfig cfg)
    {
        return aliveCounts.TryGetValue(cfg, out var count) ? count : 0;
    }

    /// Returns how many animals have died during the course of the simulation
    /// Parameters:
    /// cfg - The config that identifies the animal species
    public int GetDeadCount(SpeciesConfig cfg)
    {
        return deadCounts.TryGetValue(cfg, out var count) ? count : 0;
    }
    

}
