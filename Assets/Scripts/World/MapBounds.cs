using TMPro;
using UnityEngine;

public class MapBounds : MonoBehaviour
{
    //[SerializeField] private GameObject player;
    [SerializeField] private TextMeshProUGUI leavingText;
    [SerializeField] private playerHealth playerHealth;
    private bool outOfBounds;
    private float destructTimer = 10.49f;

    void Update()
    {
        //If the player is out of bounds and the self destruct timer is not already 0, start counting down
        if(outOfBounds && destructTimer >= 0)
        {
            destructTimer -= Time.deltaTime;
            leavingText.enabled = true;
            leavingText.text = "Leaving Mission Area:\n Destruction in " + Mathf.Round(destructTimer).ToString();
        }
        //If the player is out of bounds long enough to count to 0, they explode
        if(destructTimer <= 0)
        {
            StartCoroutine(playerHealth.Explode());
        }
    }

    void OnTriggerExit(Collider collision)
    {
        //When the player exits the trigger zone of the bounds, player is considered out of bounds
        if(collision.gameObject.CompareTag("Player"))
        {
            outOfBounds = true;
        }
    }
    void OnTriggerEnter(Collider collision)
    {
        //When the player enters the bounds' trigger zone, player is considered in bounds, the timer is reset and the
        //UI for your time left is disabled
        if(collision.gameObject.CompareTag("Player"))
        {
            outOfBounds = false;
            destructTimer = 10.49f;
            leavingText.enabled = false;
        }
    }
}
