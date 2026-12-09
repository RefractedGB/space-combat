using UnityEngine;

public class AsteroidBehaviour : MonoBehaviour
{
    [SerializeField] private GameObject CrumblyEffect;

    private int Health;

    void Start()
    {
        Health = Random.Range(5, 11);
    }

    void FixedUpdate()
    {
        if(Health <= 0)
        {
            Explode();
        }
    }

    private void Explode()
    {
        Instantiate(CrumblyEffect, gameObject.transform.position, Quaternion.identity);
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
