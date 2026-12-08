using UnityEngine;

public class AsteroidGenerator : MonoBehaviour
{
    [SerializeField] private int numOfAsteroids;
    [SerializeField] private GameObject[] asteroids;

    void Start()
    {
        for(int i = 0; i <= numOfAsteroids; i++)
        {
            GameObject asteroidStyle = asteroids[Random.Range(0, asteroids.Length -1)];
            int scaleFactor = Random.Range(200, 1500);
            asteroidStyle.transform.localScale = new Vector3(scaleFactor, scaleFactor, scaleFactor);

            Instantiate(asteroidStyle, new Vector3(Random.Range(-1250, 1250), Random.Range(-1250, 1250), Random.Range(-1250, 1250)), 
            new Quaternion(Random.Range(0,360), Random.Range(0,360), Random.Range(0,360),0));

            Debug.Log("Asteroid spawned");
        }
    }
}
