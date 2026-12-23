using UnityEngine;

public class AsteroidGenerator : MonoBehaviour
{
    [SerializeField] private int numOfAsteroids; //AMount of Asteroids to spawn
    [SerializeField] private GameObject[] asteroids; //Prefab table for Asteroids

    void Start()
    {
        //For the amount of asteroids,
        for(int i = 0; i <= numOfAsteroids; i++)
        {
            //Pick a random asteroid prefab from the table and randomise its' size slightly
            GameObject asteroidStyle = asteroids[Random.Range(0, asteroids.Length -1)];
            int scaleFactor = Random.Range(200, 1500);
            asteroidStyle.transform.localScale = new Vector3(scaleFactor, scaleFactor, scaleFactor);

            //Spawn this asteroid at a random spot within the playable area
            Instantiate(asteroidStyle, new Vector3(Random.Range(-1250, 1250), Random.Range(-1250, 1250), Random.Range(-1250, 1250)), new Quaternion(Random.Range(0,360), Random.Range(0,360), Random.Range(0,360),0), this.transform);
        }
    }
}
