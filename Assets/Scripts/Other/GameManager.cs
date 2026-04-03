using System;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    [Serializable]
    public struct Configuration
    {
        public RedSoliderEnemySpawner.Configuration redSoldierSpawnerConfig;
    }

    [Serializable]
    public struct Reference
    {
        public RedSoliderEnemySpawner.Reference redSoldierSpawnerReference;
    }

    public struct Components
    {
        public RedSoliderEnemySpawner redSoliderEnemySpawner;
    }

    public Configuration configuration;
    public Components components;
    public Reference reference;

    public void Start()
    {
        components.redSoliderEnemySpawner = new RedSoliderEnemySpawner(configuration.redSoldierSpawnerConfig, reference.redSoldierSpawnerReference);
    }

    public void Update()
    {
        components.redSoliderEnemySpawner.Update(Time.deltaTime);
    }
}
