// Assets/Scripts/Managers/GameSettings.cs
using System.Collections.Generic;
using UnityEngine;

public class GameSettings : MonoBehaviour
{
    public static GameSettings Instance { get; private set; }

    [Header("Species Settings")]
    public List<SpeciesConfig> speciesConfigs = new List<SpeciesConfig>();
    public SettlementConfig settlementConfig;
    public SettlerConfig settlerConfig;
    
    public enum MapSize   { Small, Large }
    
    [Header("Map Settings")]

    [Tooltip("Choose the overall size of the map")]
    public MapSize mapSize = MapSize.Small;

    [Tooltip("How fast grass regrows after being eaten (in seconds)")]
    public float grassRegrowTime = 30f;

    [Tooltip("Scale of Perlin noise used for terrain generation")]
    public float noiseScale = 0.1f;

    [Tooltip("Noise threshold below which tiles become water")]
    public float waterThreshold = 0.3f;

    [Tooltip("Noise threshold below which tiles become dirt")]
    public float dirtThreshold = 0.5f;
    

    [Tooltip("Number of tiles from each edge forced to water")]
    public int edgeWaterMargin = 0;

    [Header("Settlement Settings")]
    [Tooltip("Initial food resource available to the settlement")]
    public int initialFood = 20;

    [Tooltip("Build speed multiplier for settlement construction")]
    public float buildSpeed = 1f;

    [Tooltip("Hunt efficiency multiplier for settlers")]
    public float huntEfficiency = 0.5f;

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
}