using UnityEngine;

public class SpawnManager : MonoBehaviour
{
    [SerializeField] GameObject enemyPrefab;
    [SerializeField] Transform[] spawnPoints;
    
    int waveNumber = 20;
    int incrementEnemies = 5;
    int enemyCount;

    bool spawning = false;
    int spawnedThisWave = 0;

    [SerializeField] float offsetRange = 5.5f;

    float zRange = 13f;
    float xRange = 24f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
        
    }

    // Update is called once per frame
    void Update()
    {
        enemyCount = FindObjectsByType<EnemyController>(FindObjectsSortMode.None).Length;
        if(enemyCount == 0 && !spawning) { StartWave(); }
    }

    void StartWave()
    {
        spawning = true;
        spawnedThisWave = 0;
        InvokeRepeating("SpawnEnemy", 0f, 1f); 
        
    }

    void SpawnEnemy()
    {        
        Instantiate(enemyPrefab, GenerateRandomPos(), enemyPrefab.transform.rotation);
        spawnedThisWave++;

        if (spawnedThisWave >= waveNumber)
        {
            CancelInvoke("SpawnEnemy");
            spawning = false;
            waveNumber += incrementEnemies;
        }

    }

    Vector3 GenerateRandomPos()
    {
        int randomSpawnIndex = Random.Range(0, spawnPoints.Length);
        Vector3 basePos = spawnPoints[randomSpawnIndex].position;

        if (randomSpawnIndex <= 1)
        {
            float offsetX = Random.Range(-offsetRange, offsetRange);
            return new Vector3(basePos.x + offsetX, basePos.y, basePos.z);
                    }
        else
        {

            float offsetZ = Random.Range(-offsetRange, offsetRange);
            return new Vector3(basePos.x, basePos.y, basePos.z + offsetZ);

        }


    }
}
