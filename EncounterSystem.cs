using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EncounterSystem : MonoBehaviour 
{
    [SerializeField] private Encounter[] enemiesInScene;
    [SerializeField] private int maxNumEnemies;

    private EnemyManager enemyManager;

    private void Start()
    {
        enemyManager = FindFirstObjectByType<EnemyManager>();

        enemyManager.GenerateEnemiesByEncounter(enemiesInScene,maxNumEnemies);
    }

}
