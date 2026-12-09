using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class MapBounds : MonoBehaviour
{
    //[SerializeField] private GameObject player;
    [SerializeField] private TextMeshProUGUI leavingText;
    [SerializeField] private playerHealth playerHealth;
    private bool outOfBounds;
    private float destructTimer = 10.49f;

    void Update()
    {
        if(outOfBounds && destructTimer >= 0)
        {
            destructTimer -= Time.deltaTime;
            leavingText.enabled = true;
            leavingText.text = "Leaving Mission Area:\n Destruction in " + Mathf.Round(destructTimer).ToString();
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
            destructTimer = 10.49f;
            leavingText.enabled = false;
        }
    }
}
