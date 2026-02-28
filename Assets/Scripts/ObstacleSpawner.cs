using UnityEngine;

public class ObstacleSpawner : MonoBehaviour
{
    [Header("Spawned Prefabs")]
    [SerializeField] private GameObject obstacleA;
    [SerializeField] private GameObject obstacleB;

    [Header("Y Offsets")]
    [SerializeField] private float obstacleAYOffset = 0f;
    [SerializeField] private float obstacleBYOffset = 0f;

    [Header("Distance Between Spawns (world units)")]
    [SerializeField] private float startSpawnDistance = 12f;
    [SerializeField] private float minSpawnDistance = 6f;
    [SerializeField] private float distanceDecreasePerSpawn = 0.05f;

    [Header("Randomization")]
    [Tooltip("Percentage variation. 0.2 = ±20%")]
    [SerializeField] private float distanceRandomPercent = 0.2f;

    private float currentSpawnDistance;
    private float targetSpawnDistance;
    private float distanceSinceLastSpawn;

    void Start()
    {
        currentSpawnDistance = startSpawnDistance;
        RollNextSpawnDistance();
    }

    void Update()
    {
        float speed = GameSpeedController.Instance.currentSpeed;

        distanceSinceLastSpawn += speed * Time.deltaTime;

        if (distanceSinceLastSpawn >= targetSpawnDistance)
        {
            SpawnObstacle();
            distanceSinceLastSpawn = 0f;

            currentSpawnDistance = Mathf.Max(
                currentSpawnDistance - distanceDecreasePerSpawn,
                minSpawnDistance
            );

            RollNextSpawnDistance();
        }
    }

    void RollNextSpawnDistance()
    {
        float variation = currentSpawnDistance * distanceRandomPercent;

        targetSpawnDistance = Random.Range(
            currentSpawnDistance - variation,
            currentSpawnDistance + variation
        );

        targetSpawnDistance = Mathf.Max(targetSpawnDistance, minSpawnDistance);
    }

    void SpawnObstacle()
    {
        bool spawnA = Random.value < 0.5f;

        GameObject prefabToSpawn = spawnA ? obstacleA : obstacleB;
        float yOffset = spawnA ? obstacleAYOffset : obstacleBYOffset;

        Vector3 spawnPos = transform.position + Vector3.up * yOffset;

        Instantiate(prefabToSpawn, spawnPos, Quaternion.identity);
    }
}