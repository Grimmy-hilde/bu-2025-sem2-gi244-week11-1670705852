using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpawnManager : MonoBehaviour
{
    [Header("Wave Settings")]
    public Wave[] waves; 

    [Header("Spawners & Prefabs")]
    public Transform[] spawnPoints; 
    public GameObject enemyPrefab;
    public GameObject powerUpPrefab; 
    void Start()
    {
        
        StartCoroutine(WaveSequenceRoutine());
    }

    
    IEnumerator WaveSequenceRoutine()
    {
       
        for (int i = 0; i < waves.Length; i++)
        {                     
            yield return StartCoroutine(SpawnCurrentWave(waves[i]));

            
        }

        Debug.Log("End all Wave!");
    }

    
    IEnumerator SpawnCurrentWave(Wave currentWave)
    {
       
        for (int i = 0; i < currentWave.numberOfPowerUp; i++)
        {
           
            Transform randomSpForPowerUp = spawnPoints[Random.Range(0, spawnPoints.Length)];
            Instantiate(powerUpPrefab, randomSpForPowerUp.position, Quaternion.identity);
        }

        
        List<Transform> selectedSpawnPoints = new List<Transform>();
        List<Transform> availablePoints = new List<Transform>(spawnPoints);

        
        int pointsToPick = Mathf.Min(currentWave.numberOfRandomSpawnPoint, spawnPoints.Length);

        for (int i = 0; i < pointsToPick; i++)
        {
            int randomIndex = Random.Range(0, availablePoints.Count);
            selectedSpawnPoints.Add(availablePoints[randomIndex]);
            availablePoints.RemoveAt(randomIndex); 
        }

        
        yield return new WaitForSeconds(currentWave.delayStart);

        
        for (int i = 0; i < currentWave.totalSpawnEnemies; i++)
        {
            
            Transform activeSpawnPoint = selectedSpawnPoints[Random.Range(0, selectedSpawnPoints.Count)];
            Instantiate(enemyPrefab, activeSpawnPoint.position, activeSpawnPoint.rotation);

         
            if (i < currentWave.totalSpawnEnemies - 1)
            {
                yield return new WaitForSeconds(currentWave.spawnInterval);
            }
        }
    }
}
