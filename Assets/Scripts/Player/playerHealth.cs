using System.Collections;
using UnityEngine;

public class playerHealth : MonoBehaviour
{
    private PlayerFlight playerFlight;
    private PlayerWeapons playerWeapons;
    [SerializeField] private GameObject cameraFollower, ExplodeEffect, deadText;
    private bool canDie = true;

    void Start()
    {
        playerFlight = gameObject.GetComponent<PlayerFlight>();
        playerWeapons = gameObject.GetComponent<PlayerWeapons>();
    }

    void OnCollisionEnter(Collision collision)
    {
        //If the player crashes into anything or is hit by any colliders they need to immediately die
        StartCoroutine(Explode());
    }

    public IEnumerator Explode()
    {
        if(canDie)
        {
            canDie = false; //So this is only called once
            //Disable control over the ship
            playerFlight.enabled = false;
            playerWeapons.enabled = false;
            //unlock the camera from the player
            cameraFollower.SetActive(false);
            //Wait a second for dramatic effect
            yield return new WaitForSeconds(1);
            //The player's ship dissapears and spawns in a ball of fire
            gameObject.SetActive(false);
            Instantiate(ExplodeEffect, gameObject.transform.position, Quaternion.identity);
            //Text appears saying the player will restart in 5...
            deadText.SetActive(true);
            yield return null;
        }
    }
}
