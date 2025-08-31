using System.Collections.Generic;
using UnityEngine;

public class SpawnerScript : MonoBehaviour
{
    // Static list to keep track of all spawned objects in the scene
    public static List<GameObject> allSpawnedObjects = new List<GameObject>();

    // Static list to keep track of all objects that have been placed in the scene
    public static List<GameObject> placedObjects = new List<GameObject>();

    // Array of different object prefabs that can be spawned
    public GameObject[] objectPrefabs;
 
    public GameObject player;

    // Position where the player will hold picked up objects
    public Transform holdPosition;

    // List of positions where objects can be placed
    public List<Transform> placePoints;

    // ref to the UI manager for updating UI elements
    public UIManager uiManager;

    [Header("Effects")]
    // prefab for the visual effect to show when an object despawns
    public GameObject despawnEffectPrefab;

    void Update()
    {
        // when Backspace key is pressed, spawn a random object from objectPrefabs
        if (Input.GetKeyDown(KeyCode.Backspace))
        {
            // check if there are any prefabs available
            if (objectPrefabs.Length > 0)
            {
                // select a random index for spawning
                int index = Random.Range(0, objectPrefabs.Length);

                // instantiate the selected prefab at this object's position with no rotation
                GameObject spawnedObject = Instantiate(objectPrefabs[index], transform.position, Quaternion.identity);

                // add the ObjectPickup component to the spawned object to enable pickup behavior
                ObjectPickup pickup = spawnedObject.AddComponent<ObjectPickup>();

                // set properties on the pickup component
                pickup.player = player;
                pickup.holdPosition = holdPosition;
                pickup.placePoints = new List<Transform>(placePoints);
                pickup.uiManager = uiManager;
                pickup.despawnEffectPrefab = despawnEffectPrefab;

                // add spawned object to the static list for tracking
                allSpawnedObjects.Add(spawnedObject);
            }
        }
    }
}
