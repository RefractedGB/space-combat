using System.Collections;
using TMPro;
using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI waveText;
    [SerializeField] private TextMeshProUGUI enemiesLeftText;
    [SerializeField] private GameObject enemyPrefab;

    public int enemiesLeft = 0;
    private int waveNum;
    private bool spawning = false;


    void FixedUpdate()
    {
        if(enemiesLeft == 0 && !spawning)
        {
            StartCoroutine(newWave());
        }

    }

    private IEnumerator newWave()
    {
        //This bool stops the coroutine being called multiple times and spawning too many enemies
        spawning = true;
        waveNum ++; //increment the wave by one

        waveText.text = "Current Wave: " + waveNum;
        int enemiesToSpawn = Random.Range(1,waveNum);

        //Dramatic pause once the wave number has changed on screen
        yield return new WaitForSeconds(3);

        //For the amount of enemies that need to be spawned,
        for(int i = 0; i < enemiesToSpawn; i++)
        {
            //Spawn an enemy at a random location and rotation, within the playable area
            Vector3 randomLocation = new Vector3(Random.Range(-1250, 1250), Random.Range(-1250, 1250), Random.Range(-1250,1250));
            Quaternion randomRotation = new Quaternion(Random.Range(0,360), Random.Range(0,360), Random.Range(0,360), 0);
            Instantiate(enemyPrefab, randomLocation, randomRotation);
            //Update the number of enemies now in the world on the UI and in this script
            enemiesLeft = enemiesToSpawn;
            enemiesLeftText.text = "Enemies Left: " + enemiesLeft;
        }

        yield return null;
    }

    //This is called in the EnemyBehaviour script when an enemy is killed
    public void subtractEnemy()
    {
        //Minus one enemy in this script and reflect this in the UI
        enemiesLeft --;
        enemiesLeftText.text = "Enemies Left: " + enemiesLeft;
    }
}
