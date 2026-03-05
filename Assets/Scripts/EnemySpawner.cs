using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    public ObjectPool poolManager;
    public string enemyPoolName = "Enemies";

    public float spawnRate = 2f;

    float timer;

    void Update()
    {
        timer += Time.deltaTime;

        if (timer >= spawnRate)
        {
            SpawnEnemy();
            timer = 0;
        }
    }

    void SpawnEnemy()
    {
        GameObject enemy = poolManager.GetObjectFromPool(enemyPoolName);

        enemy.transform.position = transform.position;
        enemy.transform.rotation = Quaternion.identity;
    }
}