using System.Collections.Generic;
using UnityEngine;

public class MinionPool : MonoBehaviour
{
    [Header("Object Pool")]
    [SerializeField] private SmallEnemy minionPrefab;
    [SerializeField] private int poolSize = 18;
    [SerializeField] private int spawnCount = 6;

    [Header("Aparicion")]
    [SerializeField] private float spawnRadius = 1.5f;
    [SerializeField] private GameManager gameManager;

    private List<SmallEnemy> minions = new List<SmallEnemy>();

    private void Awake()
    {
        if (gameManager == null)
        gameManager = FindAnyObjectByType<GameManager>();

        CreatePool();
    }

    private void CreatePool()
    {
        for (int i = 0; i < poolSize; i++)
        {
            SmallEnemy minion = Instantiate(
                minionPrefab,
                transform.position,
                Quaternion.identity,
                transform
            );

            SmallEnemyHealth health =
                minion.GetComponent<SmallEnemyHealth>();

            health.Initialize(this);

            minion.gameObject.SetActive(false);

            minions.Add(minion);
        }
    }

    public void SpawnMinions(Transform player)
    {
            // Reproducir sonido de aparición
        if (gameManager != null)
            gameManager.PlaySpawnSound();

        int spawned = 0;

        foreach (SmallEnemy minion in minions)
        {
            if (spawned >= spawnCount)
                break;

            if (minion.gameObject.activeSelf)
                continue;

            Vector2 offset =
                Random.insideUnitCircle * spawnRadius;

            Vector3 spawnPosition =
                transform.position + new Vector3(
                    offset.x,
                    offset.y,
                    0f
                );

            minion.transform.position = spawnPosition;

            SmallEnemyHealth health =
                minion.GetComponent<SmallEnemyHealth>();

            minion.Activate(player);
            health.ResetHealth();

            spawned++;
        }
    }

    public void ReturnToPool(GameObject minionObject)
    {
        SmallEnemy minion =
            minionObject.GetComponent<SmallEnemy>();

        if (minion == null)
            return;

        minion.Deactivate();
        minion.gameObject.SetActive(false);
    }
}

