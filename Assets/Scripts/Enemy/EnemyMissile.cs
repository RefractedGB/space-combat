using System;
using UnityEngine;

public class EnemyMissile : MonoBehaviour
{
    [SerializeField] private float moveSpeed, rotateSpeed;
    [SerializeField] private GameObject explosionEffect;
    private float countdownTimer = 3f;
    private Quaternion playerRotationVector;
    private GameObject player;
    private Rigidbody rb;
    private bool dead = false;

    void Awake()
    {
        player = FindAnyObjectByType<playerHealth>().gameObject;
        rb = GetComponent<Rigidbody>();
    }

    // Update is called once per frame
    void FixedUpdate()
    {
            if(Vector3.Dot(gameObject.transform.forward, (player.transform.position - transform.position).normalized) >= 0.7)
            {
            //Get difference between enemy and player locations
            Vector3 playerdirection = player.transform.position - transform.position;
            //Turn the location difference into a rotation difference
            playerRotationVector = Quaternion.LookRotation(playerdirection, transform.up);
            //Adjust rotation and move forwards in the new direction
            transform.rotation = Quaternion.Lerp(gameObject.transform.rotation, playerRotationVector, rotateSpeed * Time.deltaTime);
            rb.linearVelocity = transform.forward * moveSpeed;
            countdownTimer = 3f;
        }
        else
        {
            rb.linearVelocity = transform.forward * moveSpeed;
            countdownTimer -= Time.deltaTime;
        }

        if(countdownTimer <= 0 && !dead)
        {
            explode();
        }
    }

    void explode()
    {
        dead = true;
        Instantiate(explosionEffect, transform.position, transform.rotation);
        Destroy(gameObject);
    }

    void OnCollisionEnter(Collision collision)
    {
        if(!dead)
        {
            explode();
        }
    }
}
