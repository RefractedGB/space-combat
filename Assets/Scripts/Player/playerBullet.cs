using UnityEngine;
using UnityEngine.Animations;

public class playerBullet : MonoBehaviour
{
    [SerializeField] private float speed, selfDestructTimer;
    private float timer;
    
    void Start()
    {
        GetComponent<Rigidbody>().AddForce(transform.parent.GetComponent<Rigidbody>().linearVelocity + (transform.forward * speed), ForceMode.Impulse);
        transform.parent = null;
    }

    void Update()
    {
        timer += Time.deltaTime;

        if (timer > selfDestructTimer)
        {
            Destroy(gameObject);
        }
    }

    void OnCollisionEnter(Collision collision)
    {
        Destroy(gameObject);
    }
}
