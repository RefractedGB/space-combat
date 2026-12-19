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

        yield return new WaitForSeconds(3);

        for(int i = 0; i < enemiesToSpawn; i++)
        {
            Vector3 randomLocation = new Vector3(Random.Range(-1250, 1250), Random.Range(-1250, 1250), Random.Range(-1250,1250));
            Quaternion randomRotation = new Quaternion(Random.Range(0,360), Random.Range(0,360), Random.Range(0,360), 0);
            Instantiate(enemyPrefab, randomLocation, randomRotation);
            enemiesLeft = enemiesToSpawn;
            enemiesLeftText.text = "Enemies Left: " + enemiesLeft;
        }

        yield return null;
    }

    public void subtractEnemy()
    {
        enemiesLeft --;
        enemiesLeftText.text = "Enemies Left: " + enemiesLeft;
    }
}
