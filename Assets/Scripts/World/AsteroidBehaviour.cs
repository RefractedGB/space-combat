using UnityEngine;

public class AsteroidBehaviour : MonoBehaviour
{
    [SerializeField] private GameObject CrumblyEffect;

    private int Health;

    void Start()
    {
        //Randomise the amount of health per asteroid to make destroying them with guns a bit less predictable
        Health = Random.Range(5, 11);
    }

    void FixedUpdate()
    {
        //Blow up if it needs to
        if(Health <= 0)
        {
            Explode();
        }
    }

    private void Explode()
    {
        //Make the special effect of being destroyed appear then destroy this asteroid
        Instantiate(CrumblyEffect, gameObject.transform.position, Quaternion.identity);
        Destroy(gameObject);
    }

    void OnCollisionEnter(Collision collision)
    {
        //If anything crashes into the asteroid it will immediately be destroyed
        Explode();
    }

    void OnTriggerEnter(Collider other)
    {
        //Reduce health by one if shot by a player's bullet
        if(other.gameObject.CompareTag("PlayerBullet"))
        {
            Health --;
        }
    }
}
