using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Unity.Jobs.LowLevel.Unsafe;
using Unity.VisualScripting;
using UnityEngine;

namespace Creatures
{
    [RequireComponent(typeof(Settler))]
    [RequireComponent(typeof(SettlerMovement))]

    ///Basic state machine that controls settler's movement and targeting behaviour
    public class SettlerBehaviour : MonoBehaviour
    {
        /// State that decides the actions of settler
        private BehaviourState state;
        private Settler settler;
        private Grid grid;
        private SettlerMovement movement;
        private Job job = Job.None;
        private static bool huntingTargetIsPredator = false;

        ///How many seconds to wait until asking for a new path to the target
        private float updatePathDelay = 1f;
        private float updatePathCounter = 0f;

        // Start is called before the first frame update
        void Start()
        {
            settler = GetComponent<Settler>();
            grid = FindAnyObjectByType<Grid>();
            movement = GetComponent<SettlerMovement>();
            state = new ReturningState(this, grid);
        }

        // Update is called once per frame
        void Update()
        {
            updatePathCounter += Time.deltaTime;
            bool shouldPathBeUpdated = updatePathCounter > updatePathDelay;
            state.UpdateState(shouldPathBeUpdated);
            if (shouldPathBeUpdated)
            {
                movement.MoveToPosition(state.GetTargetPos());
                shouldPathBeUpdated = false;
                updatePathCounter = 0f;
            }

        }

        /// Changes the SettlerBehaviour's state to change actions it can take.
        /// Parameters:
        /// state - The state that should be transitioned into.
        public void TransitionState(BehaviourState state)
        {
            this.state = state;
        }

        /// Tells the current state of SettlerBehaviour to reset the target position or target object.
        public void ResetTarget()
        {
            state.ResetTarget();
        }

        /// Returns the settler this SettlerBehaviour is attached to.
        public Settler GetSettler()
        {
            return settler;
        }

        /// Returns what state this SettlerBehaviour currently is in
        public BehaviourState GetState()
        {
            return state;
        }

        /// Changes the current job so SettlerBehaviour's BehaviourState can change on its own
        /// Parameters:
        /// job - Job to change into that represents the desired BehaviourState
        public void SetJob(Job job)
        {
            this.job = job;
        }

        /// Returns what job SettlerBehaviour currently. The job also represents its current state.
        public Job GetJob()
        {
            return job;
        }

        /// Changes whether SettlerBehaviours within the HuntingBehaviour state hunt prey or predator animals.
        /// Parameters:
        /// isPredator - Whether the target for all hunters should be predator animals or prey animals.
        public static void SetHuntingTarget(bool isPredator)
        {
            huntingTargetIsPredator = isPredator;
        }

        /// Returns whether the current hunting target is a predator animal or prey animal.
        public static bool GetHuntingTargetIsPredator()
        {
            return huntingTargetIsPredator;
        }
    }
}