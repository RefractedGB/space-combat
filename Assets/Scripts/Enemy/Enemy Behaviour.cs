using System.Collections;
using UnityEngine;

public class EnemyBehaviour : MonoBehaviour
{
    private GameObject player;
    private EnemySpawner spawner;
    [SerializeField] private GameObject missile, explosionEffect;
    private Rigidbody rb;
    [SerializeField] private float  travelSpeed,  turnSpeed, rayDistance, maxLockOnTimer;
    [SerializeField] private Transform TopRay, LeftRay, BottomRay, RightRay;
    private LayerMask dangerLayer;
    private bool  dead = false;
    private float health = 5, lockOnTimer;
    private Vector3 safeDirection;
    private Quaternion playerRotationVector;

    void Start()
    {
        player = FindAnyObjectByType<playerHealth>().gameObject; //Find the player through one of the scripts attached to them. There is only ever one player so this shouldn't become a problem
        dangerLayer = LayerMask.GetMask("Obstacle"); //This is the layer the enemy wants to avoid crashhing into
        rb = gameObject.GetComponent<Rigidbody>(); //rb is necessary for movement
        lockOnTimer = maxLockOnTimer; //maxLockOn is the amount of time the enemy needs to look at a player to shoot a missile at them
        spawner = FindAnyObjectByType<EnemySpawner>(); //The script managing enemy waves
    }


    void FixedUpdate()
    {
        //SafetyCheck fires Raycasts from pre determined points that look for obstacles, if any of them return true the enemy will attempt to dodge it, using bias as the new direction to turn
        safeDirection = SafetyCheck();
        
        //If the enemy isn't dead and safeDirection hasn't changed then it follows the player, else it tries to dodge
        if(!dead)
        {     
            if(safeDirection == Vector3.zero)
            {
                FollowPlayer();
            }
            else
            {
                SaveYourself(safeDirection);
            }
        }

        //If the enemy is shot enough it needs to die, check for dead as we only want to call this once
        if(health <= 0 && !dead)
        {
            Explode();
        }

        //If the enemy is facing the player,
        if(Vector3.Dot(gameObject.transform.forward, (player.transform.position - transform.position).normalized) >= 0.7)
        {
            //Count down the lock on timer
            lockOnTimer -= Time.deltaTime;

            //When the timer reaches zero, fire a missile then reset the timer
            if(lockOnTimer <= 0 && !dead)
            {
                Instantiate(missile, new Vector3(transform.position.x +1,transform.position.y - 0.5f,0), transform.rotation);
                lockOnTimer = maxLockOnTimer;
            }
        }
    }
    void FollowPlayer()
    {
        //Get difference between enemy and player locations
        Vector3 playerdirection = player.transform.position - transform.position;
        //Turn the location difference into a rotation difference
        playerRotationVector = Quaternion.LookRotation(playerdirection, transform.up);
        //Adjust rotation and move forwards in the new direction
        transform.rotation = Quaternion.Lerp(gameObject.transform.rotation, playerRotationVector, turnSpeed * Time.deltaTime);
        rb.linearVelocity = transform.forward * travelSpeed;
    }

    void SaveYourself(Vector3 direction)
    {
        //Move forward at the normal speed
        rb.linearVelocity = transform.forward * travelSpeed;
        //Change direction to where there will be empty space
        playerRotationVector = Quaternion.LookRotation(direction, transform.up);
        transform.rotation = Quaternion.Lerp(gameObject.transform.rotation, playerRotationVector, turnSpeed);
        Debug.Log("Avoiding Obstacle");
    }

    Vector3 SafetyCheck()
    {

        //make a new set of checks since last frame
        bool TopDanger = false;
        bool RightDanger = false;
        bool LeftDanger = false;
        bool BottomDanger = false;
        bool AllDanger = false;
        Vector3 thisCheck = Vector3.zero;

        //Cast rays from the 4 points, return true if there is an obstacle in its path
        if(Physics.Raycast(TopRay.position, TopRay.forward, rayDistance, dangerLayer))
        {
            TopDanger = true;
        }
        
        if(Physics.Raycast(LeftRay.position, LeftRay.forward, rayDistance, dangerLayer))
        {
            LeftDanger = true;
        }

        if(Physics.Raycast(RightRay.position, RightRay.forward, rayDistance, dangerLayer))
        {
            RightDanger = true;
        }

        if(Physics.Raycast(BottomRay.position, BottomRay.forward, rayDistance, dangerLayer))
        {
            BottomDanger = true;
        }

        //If all 4 rays are returning true there needs to be an emergency override so that the ship doesn't get told to go nowhere if left is telling it to move 
        //right while right is telling it to go left, or similar for up and down
        if(TopDanger && LeftDanger && RightDanger && BottomDanger)
        {
            AllDanger = true;
            thisCheck = new Vector3(turnSpeed,0,0);
        }

        //If the danger is above the enemy, it should pitch down to avoid it
        if(TopDanger !& AllDanger)
        {
            thisCheck += new Vector3(-turnSpeed,0,0);
        }
        //If the danger is to the left of the enemy, it should yaw right to avoid it
        else if(LeftDanger !& AllDanger)
        {
            thisCheck += new Vector3(0,turnSpeed,0);
        }
        //If the danger is to the right of the enemy, it should yaw left to avoid it
        else if(RightDanger !& AllDanger)
        {
            thisCheck += new Vector3(0,-turnSpeed,0);
        }
        //If the danger is above the enemy, it should pitch up to avoid it
        else if(BottomDanger !& AllDanger)
        {
            thisCheck += new Vector3(turnSpeed,0,0);
        }

        //In the scenario where i.e. up and right are dangerous, the ship should pitch down and yaw left because each check adds to the vector

        return thisCheck; //send the finalised vector back to Update
    }

    private IEnumerator Explode()
    {
        //prevent all further actions to try and hurt the player or move more, then destroy self and make an explosion effect
        dead = true;
        yield return new WaitForSeconds(1f);
        Instantiate(explosionEffect, transform.position, transform.rotation);
        Destroy(gameObject);
        spawner.subtractEnemy();
        yield return null;
    }
    void OnCollisionEnter(Collision collision)
    {
        StartCoroutine(Explode());
    }
    void OnTriggerEnter(Collider other)
    {
        if(other.gameObject.CompareTag("PlayerBullet"))
        {
            health--;
        }
    }

    void OnDrawGizmosSelected()
    {
        //Let me see in scene view where the rays are pointing
        Gizmos.DrawRay(TopRay.position, TopRay.forward * rayDistance);
        Gizmos.DrawRay(LeftRay.position, LeftRay.forward * rayDistance);
        Gizmos.DrawRay(RightRay.position, RightRay.forward * rayDistance);
        Gizmos.DrawRay(BottomRay.position, BottomRay.forward * rayDistance);
    }
}
