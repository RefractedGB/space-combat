using UnityEngine;

public class AsteroidBehaviour : MonoBehaviour
{
    private int Health = 7;

    void FixedUpdate()
    {
        if(Health <= 0)
        {
            Explode();
        }
    }

    private void Explode()
    {
        Destroy(gameObject);
    }

    void OnCollisionEnter(Collision collision)
    {
        Explode();
    }

    void OnTriggerEnter(Collider other)
    {
        Debug.Log("Trigger Detected");
        if(other.gameObject.CompareTag("PlayerBullet"))
        {
            Health --;
        }
    }
}
