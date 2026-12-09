using System.Collections;
using Unity.Mathematics;
using UnityEngine;

public class playerHealth : MonoBehaviour
{
    private PlayerFlight playerFlight;
    private PlayerWeapons playerWeapons;
    [SerializeField] private GameObject cameraFollower, ExplodeEffect;
    private int Health = 100;

    void Start()
    {
        playerFlight = gameObject.GetComponent<PlayerFlight>();
        playerWeapons = gameObject.GetComponent<PlayerWeapons>();
    }

    void FixedUpdate()
    {
        if(Health <= 0)
        {
            Explode();
        }
    }

    void OnCollisionEnter(Collision collision)
    {
        StartCoroutine(Explode());
    }

    public IEnumerator Explode()
    {
        playerFlight.enabled = false;
        playerWeapons.enabled = false;
        cameraFollower.SetActive(false);
        yield return new WaitForSeconds(1);
        gameObject.SetActive(false);
        Instantiate(ExplodeEffect, gameObject.transform.position, Quaternion.identity);
        yield return null;
    }
}
