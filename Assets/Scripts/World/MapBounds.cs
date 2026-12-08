using TMPro;
using UnityEngine;

public class MapBounds : MonoBehaviour
{
    //[SerializeField] private GameObject player;
    [SerializeField] private TextMeshProUGUI leavingText;
    [SerializeField] private playerHealth playerHealth;

    //private Vector3 playerPos;
    //[SerializeField] private Vector3 minPlayerPos, maxPlayerPos;
    private bool outOfBounds;
    private float destructTimer = 10f;

    void Update()
    {
        /*playerPos = player.transform.position;

        if(playerPos.x < minPlayerPos.x || playerPos.y < minPlayerPos.y || playerPos.z < minPlayerPos.z ||
           playerPos.x > maxPlayerPos.x || playerPos.y > maxPlayerPos.y || playerPos.z < maxPlayerPos.z)
        {
            outOfBounds = true;
            Debug.Log("Out of Bounds");
        }
        else
        {
            outOfBounds = false;
            destructTimer = 10f;
        }*/

        if(outOfBounds)
        {
            destructTimer -= Time.deltaTime;
            leavingText.text = "Leaving Mission Area:\n Destruction in " + destructTimer.ToString();
        }
        if(destructTimer <= 0)
        {
            StartCoroutine(playerHealth.Explode());
        }
    }

    void OnTriggerExit(Collider collision)
    {
        if(collision.gameObject.CompareTag("Player"))
        {
            outOfBounds = true;
        }
    }
    void OnTriggerEnter(Collider collision)
    {
        if(collision.gameObject.CompareTag("Player"))
        {
            outOfBounds = false;
            destructTimer = 10f;
        }
    }
}
