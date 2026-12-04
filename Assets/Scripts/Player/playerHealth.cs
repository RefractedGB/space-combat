using UnityEngine;

public class playerHealth : MonoBehaviour
{
    PlayerFlight playerFlight;
    CameraFollower cameraFollower;
    private int Health = 100;

    void FixedUpdate()
    {
        if(Health <= 0)
        {
            Explode();
        }
    }

    void OnCollisionEnter(Collision collision)
    {
        if(collision.gameObject.CompareTag("Enemy Bullet"))
        {
            Health -= 8;
        }

        else if(collision.gameObject.CompareTag("Enemy Missile"))
        {
            Health -= 73;
        }
    }

    void Explode()
    {
        playerFlight.enabled = false;
        cameraFollower.enabled = false;
    }
}
