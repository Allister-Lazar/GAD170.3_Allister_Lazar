using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpinningObstacle : MonoBehaviour
{
    // Rotation speed vector (degrees per second), default spins around Y-axis
    public Vector3 rotationSpeed = new Vector3(0, 100, 0);

    void Start()
    {
        // renderer component changes colour
        Renderer renderer = GetComponent<Renderer>();
        if (renderer != null)
        {
            // set obstacle colour = red
            renderer.material.color = Color.red;
        }
    }

    void Update()
    {
        // rotates the obstacle around the axis according to rotationSpeed each frame
        transform.Rotate(rotationSpeed * Time.deltaTime);

        // when Q is pressed, randomly switch rotation
        if (Input.GetKeyDown(KeyCode.Q))
        {
            // -1 = left +1 = right (switching directions)
            int direction = Random.Range(0, 2) == 0 ? -1 : 1;
            rotationSpeed.y = Mathf.Abs(rotationSpeed.y) * direction;
        }
    }
}
