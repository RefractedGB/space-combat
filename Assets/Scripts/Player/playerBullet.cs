using System.Collections;
using UnityEngine;
using UnityEngine.Animations;

public class playerBullet : MonoBehaviour
{
    [SerializeField] private float speed, selfDestructTimer;
    [SerializeField] private GameObject effect;
    private float timer;
    
    void Start()
    {
        //Add all of the force when spawned so it doesn't accelerate over time, the way a real bullet (Gyrojet guns aside) works
        GetComponent<Rigidbody>().AddForce(transform.parent.GetComponent<Rigidbody>().linearVelocity + (transform.forward * speed), ForceMode.Impulse);
        transform.parent = null; //The object is unparented after being instantiated so that it carries the player's momentum when spawned, but doesn't move with the player afterwards which would feel strange
    }

    void Update()
    {
        timer += Time.deltaTime;

        if (timer > selfDestructTimer)
        {
            //Self destruct after a maximum time so we don't get thousands of bullets slowing down the computer
            Destroy(gameObject);
        }
    }

    void OnCollisionEnter(Collision collision)
    {
        StartCoroutine(Despawn());
    }

    private IEnumerator Despawn()
    {
        //Make the particle effect appear before destroying the bullet
        Instantiate(effect, transform.position, transform.rotation);
        yield return new WaitForSeconds(0.1f);
        Destroy(gameObject);
        yield return null;
    }
}
