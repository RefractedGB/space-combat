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
        currentCannon = Cannons[0];
        Audios = GetComponent<AudioSource>();
    }

    void FixedUpdate()
    {
        if(FireGun.IsPressed() && canShoot)
        {
            StartCoroutine(ShootGun());
        }
    }

    private IEnumerator ShootGun()
    {
        canShoot = false;
        Instantiate(Bullet, currentCannon.transform.position, transform.rotation, gameObject.transform);
        Audios.Play();
        if(currentCannon == Cannons[Cannons.Length -1])
        {
            currentCannon = Cannons[0];
            cannonCounter = 0;
        }
        else
        {
            cannonCounter ++;
            currentCannon = Cannons[cannonCounter];
        }
        yield return new WaitForSeconds(gunDelay);
        canShoot = true;
        yield return null;
    }
}
