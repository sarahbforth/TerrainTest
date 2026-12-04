using UnityEngine;

public class Billboard : MonoBehaviour
{
    void LateUpdate()
    {
        // Get the direction
        Vector3 direction = transform.position - Camera.main.transform.position;
        
        // doesn't tilts into the floor
        direction.y = 0;

        // Turn the sprite to face the camera
        if (direction != Vector3.zero)
        {
            transform.forward = direction;
        }
    }
}