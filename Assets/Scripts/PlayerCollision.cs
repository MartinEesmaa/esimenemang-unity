using UnityEngine;

public class PlayerCollision : MonoBehaviour
{
    public PlayerMovement movement;

    void OnCollisionEnter (Collision collisioninfo)
    {
        if(collisioninfo.collider.tag == "Obstacle")
        {
            movement.enabled = false;
            Debug.Log("We hit an obstacle");
        }
    }
}
