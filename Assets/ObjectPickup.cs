using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ObjectPickup : MonoBehaviour
{
    public GameObject player;

    // Position where the player holds the object
    public Transform holdPosition;
    public float pickupRange = 2f;

    // Whether the player is near enough to pick up the object
    public bool isNearPlayer = false;

    // Rigidbody component for physics manipulation
    public Rigidbody rb;

    [Header("Placement Settings")]
    // List of potential placement points for the plant
    public List<Transform> placePoints;

    // Index to track which placement point is selected
    private int currentPlaceIndex = 0;

    // key to cycle through place points (has not been tested due to time constraints)
    public KeyCode cyclePlacePointKey = KeyCode.Tab;
    public KeyCode placeKey = KeyCode.R;

    // Whether the object has been placed
    public bool isPlaced = false;

    // ref to UIManager to update UI when plant is picked up or placed
    public UIManager uiManager;

    [Header("Effects")]
    // prefab for effect when object despawns
    public GameObject despawnEffectPrefab;



    void Start()
    {
        // rigidbody component for physics control
        rb = GetComponent<Rigidbody>();
    }

    void Update()
    {
        // if the player is near the object and E is pressed, attempt pickup
        if (isNearPlayer && Input.GetKeyDown(KeyCode.E))
        {
            Debug.Log("E pressed and player is near, attempting pickup...");
            PickupObject();
        }

        // if the object is held at the hold position and player presses Q, try to place it at the place point
        if (transform.parent == holdPosition && Input.GetKeyDown(KeyCode.Q))
        {
            TryPlaceObject();
        }

        // player presses cyclePlacePointKey (Tab) to cycle through place points (non functional)
        if (transform.parent == holdPosition && Input.GetKeyDown(cyclePlacePointKey))
        {
            CyclePlacePoint();
        }
    }


    void OnTriggerEnter(Collider other)
    {
        // Detect when player is near for plant pickup
        if (other.CompareTag("Player"))
        {
            isNearPlayer = true;
            Debug.Log("Player is near the object.");
        }

        // detect collision with obstacle when plant is held
        if (other.CompareTag("Obstacle") && transform.parent != null)
        {
            Debug.Log("[Trigger] Obstacle hit while held");

            PlantScript plantScript = GetComponent<PlantScript>();
            if (plantScript != null)
            {
                // calculate damage based on plant fragility and apply
                float baseDamage = 5f;
                float damage = baseDamage * plantScript.Fragility;
                plantScript.TakeDamage(damage);
                Debug.Log($"[Trigger] Applying {damage} damage");
            }
        }
    }


    void OnTriggerExit(Collider other)
    {
        // detect when player moves away from the plant
        if (other.CompareTag("Player"))
        {
            isNearPlayer = false;
            Debug.Log("Player left the object.");
        }
    }


    // script to pick up the object when player is near
    public void PickupObject()
    {
        if (isNearPlayer && player != null && holdPosition != null)
        {
            // disable physics to prevent glitches
            rb.isKinematic = true;
            rb.velocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;

            // move and rotate the plant to the hold position
            transform.position = holdPosition.position;
            transform.rotation = holdPosition.rotation;

            // sets hold position as the parent transform to keep the help plant attached to player
            transform.parent = holdPosition;
            isPlaced = false;

            // remove object from the placed objects list
            SpawnerScript.placedObjects.Remove(this.gameObject);
            Debug.Log("Object picked up: " + gameObject.name);

            // Update UI to show picked up object
            if (uiManager != null)
            {
                Debug.Log("Calling UIManager.SetCurrentPickedObject");
                uiManager.SetCurrentPickedObject(this);
            }
            else
            {
                Debug.LogWarning("UIManager reference is null in ObjectPickup.");
            }

            // Destroy all not picked or placed objects 
            List<GameObject> toRemove = new List<GameObject>();
            foreach (GameObject obj in SpawnerScript.allSpawnedObjects)
            {
                if (obj == null || obj == this.gameObject)
                    continue;

                bool isHeld = obj.transform.parent == holdPosition;
                bool isPlaced = SpawnerScript.placedObjects.Contains(obj);

                if (!isHeld && !isPlaced)
                {
                    Debug.Log($"Destroying object: {obj.name}");

                    ObjectPickup otherPickup = obj.GetComponent<ObjectPickup>();

                    // Instantiate despawn effect if available
                    if (otherPickup != null)
                    {
                        if (otherPickup.despawnEffectPrefab != null)
                        {
                            Debug.Log($"Instantiating despawn effect for {obj.name}");
                            Instantiate(otherPickup.despawnEffectPrefab, obj.transform.position, Quaternion.identity);
                        }
                        else
                        {
                            Debug.LogWarning($"Despawn effect prefab is null for {obj.name}");
                        }
                    }
                    else
                    {
                        Debug.LogWarning($"No ObjectPickup component found on {obj.name}");
                    }

                    // Destroy the game object
                    Destroy(obj);
                    toRemove.Add(obj);
                }
                else
                {
                    Debug.Log($"Keeping object: {obj.name} | Held: {isHeld}, Placed: {isPlaced}");
                }
            }

            // Remove destroyed objects from the allSpawnedObjects list
            foreach (GameObject obj in toRemove)
            {
                SpawnerScript.allSpawnedObjects.Remove(obj);
            }
        }
    }


    // For placing the held object on a place point close to player
    public void TryPlaceObject()
    {
        foreach (Transform point in placePoints)
        {
            // to check if object is close enough
            float distance = Vector3.Distance(transform.position, point.position);
            if (distance < 1.5f)
            {
                // detaches object from hold position
                transform.parent = null;

                // snaps object to the placement point
                transform.position = point.position;
                transform.rotation = point.rotation;

                // Enable physics
                rb.isKinematic = false;
                isPlaced = true;

                // add new object to placed objects list
                if (!SpawnerScript.placedObjects.Contains(this.gameObject))
                {
                    SpawnerScript.placedObjects.Add(this.gameObject);
                    Debug.Log("Object added to placed list.");
                }

                Debug.Log("Object placed on point: " + point.name);
                return;
            }
        }

        Debug.Log("Not near a place point. Cannot place.");
    }



    // Cycles through the list of placement points (Non functional but code may break if removed
    public void CyclePlacePoint()
    {
        if (placePoints.Count == 0) return;
        currentPlaceIndex = (currentPlaceIndex + 1) % placePoints.Count;
        Debug.Log("Selected Place Point: " + placePoints[currentPlaceIndex].name);
    }
}

