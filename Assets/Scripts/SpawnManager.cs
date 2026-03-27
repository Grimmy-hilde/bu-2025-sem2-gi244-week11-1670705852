using System.Collections;
using UnityEngine;

public class SpawnManager : MonoBehaviour
{
    public Transform[] spawnPoints;
    public GameObject enemyPrefab;

    void Start()
    {
        StartCoroutine(SpanwRoutine());
        //InvokeRepeating(nameof(RandomSpawn), 0, 5f);

        //StartCoroutine(hello());
        //StartCoroutine(goodbye());
    }

    IEnumerator SpanwRoutine()
    {
        yield return new WaitForSeconds(5);
        while (true)
        {
            RandomSpawn();
            yield return new WaitForSeconds(3);
        }
    }

    void RandomSpawn()
    {
        var index = Random.Range(0, spawnPoints.Length);
        var spawnPoint = spawnPoints[index];
        Instantiate(enemyPrefab, spawnPoint.position,Quaternion.identity);
    }

    IEnumerator goodbye()
    {
        yield return new WaitForSeconds(1);
        Debug.Log("bye" + Time.frameCount + " " + Time.time);
    }
    IEnumerator hello()
    {
        Debug.Log("Hello" + Time.frameCount);
        yield return null;
    }
}
