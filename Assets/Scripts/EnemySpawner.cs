//https://chatgpt.com/share/6b240902-40b4-83ec-86b8-c67deb2046fa
// https://chatgpt.com/share/6b2408d5-9100-83ec-a72f-b4046e575880
using System.Collections;
using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private EnvironmentManager environmentManager;
    [SerializeField] private Camera arCamera;
    [SerializeField] private PlayerHealth playerHealth;
    [SerializeField] private GameObject enemyPrefab;

    [Header("Spawn Settings")]
    [SerializeField] private float spawnInterval = 3f;
    [SerializeField] private int maximumEnemies = 5;

    private int currentEnemyCount;
    private bool spawning;

    private void Update()
    {
        if (environmentManager == null ||
            playerHealth == null ||
            enemyPrefab == null)
            return;

        if (!environmentManager.AreaReady ||
            playerHealth.IsGameOver)
            return;

        if (!spawning)
        {
            spawning = true;
            StartCoroutine(SpawnEnemies());
        }
    }

    private IEnumerator SpawnEnemies()
    {
        while (currentEnemyCount < maximumEnemies)
        {
            if (!environmentManager.AreaReady ||
                playerHealth.IsGameOver)
                break;

            if (environmentManager.TryGetRandomSpawnPosition(
                out Vector3 spawnPosition))
            {
                Vector3 floorNormal =
                    environmentManager.SelectedPlane.transform.up;

                Vector3 enemyPosition =
                    spawnPosition + floorNormal * 0.8f;

                Quaternion enemyRotation =
                    Quaternion.FromToRotation(
                        Vector3.up, floorNormal);

                GameObject enemy = Instantiate(
                    enemyPrefab,
                    enemyPosition,
                    enemyRotation);

                EnemyMovement movement =
                    enemy.GetComponent<EnemyMovement>();

                if (movement != null)
                {
                    movement.Initialize(
                        environmentManager,
                        playerHealth,
                        arCamera);
                }

                currentEnemyCount++;

                Debug.Log("Enemy spawned!");
            }

            yield return new WaitForSeconds(spawnInterval);
        }

        spawning = false;
    }
}
