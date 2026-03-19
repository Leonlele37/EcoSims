using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

namespace Creatures
{

    /// Holds settler's lifecycle parameters and manages them
    public class Settler : MonoBehaviour
    {
        //Default value higher than allowed maxHunger to ensure that it will be properly set to maxHunger after config has loaded.
        private float currentHunger = 1000f;
        private float reproductionCounter = 0f;

        [SerializeField]
        private Sprite[] sprites;

        /// Stats that all Settlers share.
        public SettlerConfig config;

        private static Settlement settlement;
        private Hut home;

        protected void Start()
        {
            GameSettings gameSettings = FindAnyObjectByType<GameSettings>();
            SettlerConfig tentativeConfig = null;
            if (gameSettings == null) {
                if (config == null)
                {
                    Debug.LogError("Settler has no config");
                }
                else
                {
                    Debug.LogWarning("Settler is using default config because it couldn't find GameSettings.");
                }
            }
            else
            {
                tentativeConfig = gameSettings.settlerConfig;
                if(tentativeConfig != null)
                {
                    config = tentativeConfig;
                }
                else
                {
                    Debug.LogError("Settler has no config");
                }
            }

            //Checks if there's an instance of settlement to assign the settler to and prevents placing them otherwise.
            settlement = FindFirstObjectByType<Settlement>();
            if (settlement == null)
            {
                Debug.Log("There is no settlement for this settler to live in.");
                Destroy(gameObject);
                return;
            }
            //If there's no space left in the settlement, the settler will be destroyed.
            if (!settlement.TryAddingPerson(this))
                Destroy(gameObject);
            else
            {
                //Gives the villager a hut to return to
                home=settlement.FindHome();
            }

            GetComponent<SpriteRenderer>().sprite = sprites[Random.Range(0,sprites.Length)];
        }

        private void Update()
        {
            if (currentHunger < config.hungerThreshold)
            {
                Eat();
            }
            else
            {
                Mathf.Min(currentHunger, config.maxHunger);
            }
                LoseEnergy();

            reproductionCounter += Time.deltaTime;
            if (reproductionCounter >= config.reproductionCooldown)
            {
                Reproduce();
            }

            if (currentHunger <= 0)
            {
                Die();
            }
        }

        /// Takes food from the settlement's storage if there is any.
        private protected void Eat()
        {
            int foodAmount = settlement.RemoveFood(1);
            currentHunger = Mathf.Min(currentHunger + (foodAmount * 30f), config.maxHunger);
        }

        /// Decreases currentHunger by hungerRate depending on how much time has passed.
        private void LoseEnergy()
        {
            currentHunger -= config.hungerRate * Time.deltaTime;
            currentHunger = Mathf.Clamp(currentHunger, 0, config.maxHunger);
        }

        ///Removes Settler from any lists in settlement and calls Destroy() on itself
        public void Die()
        {
            settlement.RemovePerson(this);
            Destroy(gameObject);
        }

        /// Calls SpawnSettler and resets reproductionCounter.
        private void Reproduce()
        {
            reproductionCounter = 0f;
            if (!settlement.isFull()) 
            {
                StartCoroutine(SpawnSettler()); 
            }

        }

        /// Returns which Hut the settler lives in.
        public Hut GetHome()
        {
            return home;
        }

        /// Instantiates new Settler after a delay of 1 second.
        private IEnumerator SpawnSettler()
        {
            yield return new WaitForSeconds(1);
            Instantiate(gameObject, transform.position, Quaternion.identity);
        }
    }
}