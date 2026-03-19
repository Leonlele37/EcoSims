using Creatures;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

[RequireComponent(typeof(SettlerBehaviour))]
[RequireComponent(typeof(AStarMovement))]

/// Links SettlerBehaviour to AStarMovement
public class SettlerMovement : MonoBehaviour
{
    /// Movement script used to generate the path to desired tile.
    private AStarMovement movementScript;
    private float movementSpeed;

    // Start is called before the first frame update
    void Start()
    {
        movementScript = GetComponent<AStarMovement>();
        movementSpeed = GetComponent<SettlerBehaviour>().GetSettler().config.movementSpeed;
        movementScript.SetMovementSpeed(movementSpeed);
    }

    /// Tells the movement script to generate a path and resets SettlerBehaviour's target if path is invalid
    public void MoveToPosition(Vector3Int targetpos)
    {
        if (!movementScript.GenerateNewPath(targetpos))
        {
            GetComponent<SettlerBehaviour>().ResetTarget();
        }
    }
}
