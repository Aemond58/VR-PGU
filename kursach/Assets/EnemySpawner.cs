using UnityEngine;
using System.Collections;

public class EnemySpawner : MonoBehaviour
{
    public GameObject enemyPrefab;
    public Transform player;

    public float spawnRadius = 15f;
    public float spawnDelay = 2f;
    public int maxEnemies = 10;

    int aliveEnemies = 0;

    void Start()
    {
        StartCoroutine(SpawnLoop());
    }

    IEnumerator SpawnLoop()
    {
        while (true)
        {
            if (aliveEnemies < maxEnemies)
                SpawnEnemy();

            yield return new WaitForSeconds(spawnDelay);
        }
    }

    void SpawnEnemy()
    {
        Vector2 rnd = Random.insideUnitCircle.normalized * spawnRadius;
        Vector3 pos = player.position + new Vector3(rnd.x, 0, rnd.y);

        GameObject enemy = Instantiate(enemyPrefab, pos, Quaternion.identity);
        aliveEnemies++;

        Enemy e = enemy.GetComponent<Enemy>();
        e.player = player;
        e.OnDeath += () => aliveEnemies--;
    }
}
