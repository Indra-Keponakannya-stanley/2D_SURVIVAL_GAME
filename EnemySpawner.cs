using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    public float spawnRate = 0.5f;
    public int maxEnemies = 30;

    private float spawnTimer;
    private int currentEnemies = 0;
    private Camera cam;

    void Start()
    {
        cam = Camera.main;
    }

    void Update()
    {
        spawnTimer += Time.deltaTime;

        if (spawnTimer >= spawnRate && currentEnemies < maxEnemies)
        {
            SpawnEnemy();
            spawnTimer = 0f;
        }
    }

    void SpawnEnemy()
    {
        GameObject enemy = EnemyPool.Instance.GetEnemy();
        enemy.transform.position = GetSpawnPosition();
        enemy.GetComponent<Enemy>().ResetEnemy();
        currentEnemies++;
    }

    Vector2 GetSpawnPosition()
    {
        Vector2 viewportPos = Vector2.zero;
        int side = Random.Range(0, 4);

        switch (side)
        {
            case 0: viewportPos = new Vector2(Random.value, 1.1f); break;
            case 1: viewportPos = new Vector2(1.1f, Random.value); break;
            case 2: viewportPos = new Vector2(Random.value, -0.1f); break;
            case 3: viewportPos = new Vector2(-0.1f, Random.value); break;
        }

        return cam.ViewportToWorldPoint(viewportPos);
    }

    public void EnemyDied()
    {
        currentEnemies--;
    }
}