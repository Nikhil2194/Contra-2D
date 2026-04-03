using System;
using UnityEngine;

public class RedSoliderEnemySpawner
{  
    [Serializable]
    public struct Configuration
    {
        public GameObject redSoliderPrefab;
        public float spawnRange;
        public float maxSpawnTimeInterval;
        public float minSpawnTimeInterval;
    }

    [Serializable]
    public struct Reference
    {
        public Transform spawnerTransform;
    }

    public struct State
    {
        public float timer;
        public float distanceToPlayer;
        public float randInterval;
    }

    public Configuration configuration;
    public Reference reference;
    public State state;

    public RedSoliderEnemySpawner(Configuration configuration, Reference reference)
    {
        this.configuration = configuration;
        this.reference = reference;

        state.randInterval = 1f;
        state.timer = 0f;
    }

    public void Update(float deltaTime)
    {
        state.distanceToPlayer = Vector3.Distance(PlayerMovements.playerPos, reference.spawnerTransform.position);
        if (state.distanceToPlayer <= configuration.spawnRange)
        {
            if (PlayerMovements.playerPos.x < reference.spawnerTransform.position.x)
            {
                state.timer += deltaTime;
                if (state.timer >= state.randInterval)
                {
                    state.timer = 0f;
                    SpawnEnemy();
                    state.randInterval = UnityEngine.Random.Range(configuration.minSpawnTimeInterval, configuration.maxSpawnTimeInterval);
                }
            }
        }
    }

    public void SpawnEnemy()
    {
       var enemy =UnityEngine.GameObject. Instantiate(configuration.redSoliderPrefab, reference.spawnerTransform.position, Quaternion.identity);
       enemy.transform.SetParent(reference.spawnerTransform);
    }
}
