using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerWeapons : MonoBehaviour
{
    //Initialisations
    public InputAction FireGun, FireMissile, SwitchTarget; //References to control scheme
    [SerializeField] private AudioSource Audios;
    [SerializeField] private GameObject Bullet, Missile; //References to weapons to be instantiated
    [SerializeField] private GameObject[] Cannons;
    private GameObject currentCannon;
    private int cannonCounter = 0;
    private bool canShoot = true;

    [SerializeField] private float gunDelay;

    //Controls need to be enabled to function properly
    void OnEnable()
    {
        FireGun.Enable();
        FireMissile.Enable();
        SwitchTarget.Enable();
    }

    //Some errors may occur if controls are not disabled with the object
    void OnDisable()
    {
        FireGun.Disable();
        FireMissile.Disable();
        SwitchTarget.Disable();
    }

    void Start()
    {
        currentCannon = Cannons[0]; //Cannons are an array of each point that will spawn a bullet, sequentially
        Audios = GetComponent<AudioSource>();
    }

    void FixedUpdate()
    {
        //When the gun button is pressed, shoot a bullet
        if(FireGun.IsPressed() && canShoot)
        {
            StartCoroutine(ShootGun());
        }
    }

    private IEnumerator ShootGun()
    {
        canShoot = false; //turn on the cooldown till the next shot
        Instantiate(Bullet, currentCannon.transform.position, transform.rotation, gameObject.transform); //Fire the bullet object at the point of the current cannon in sequence
        Audios.Play();
        //If all cannons have been shot, the next cannon to shoot will be the first in the array
        if(currentCannon == Cannons[Cannons.Length -1])
        {
            currentCannon = Cannons[0];
            cannonCounter = 0;
        }
        //Otherwise, the next cannon to shoot will be the next one in the array
        else
        {
            cannonCounter ++;
            currentCannon = Cannons[cannonCounter];
        }
        yield return new WaitForSeconds(gunDelay);
        //After waiting for the cooldown, the next shot can be fired
        canShoot = true;
        yield return null;
    }
}
