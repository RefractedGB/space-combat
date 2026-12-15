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
        StartCoroutine(Despawn());
    }

    private IEnumerator Despawn()
    {
        Instantiate(effect, transform.position, transform.rotation);
        yield return new WaitForSeconds(0.1f);
        Destroy(gameObject);
        yield return null;
    }
}
