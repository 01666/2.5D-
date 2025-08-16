using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyManager : MonoBehaviour
{
    [SerializeField] private EnemyInfo[] allEnemies;
    [SerializeField] private List<Enemy> currentEnemies;

    private static GameObject instance;

    private const float LEVEL_MODIFIER = 0.5F;

    private void Awake()
    {
        #region 设置单例 登记DontDestroyOnLoad
        if (instance != null)
        {
            Destroy(gameObject);
        }
        else
        {
            instance = gameObject;
        }

        DontDestroyOnLoad(gameObject);
        #endregion
    }


    public void GenerateEnemiesByEncounter(Encounter[] encounters,int maxNumEnemies)//通过OverWorld场景中的EncounterSystem来调用
    {
        currentEnemies.Clear();
        int numEnemies = Random.Range(1,maxNumEnemies +1 );//随机产生要生成的敌人数

        for (int i = 0;i<numEnemies;i++)
        {
            #region 从遭遇类型中 随机选择敌人登记
              Encounter temEncounter = encounters[Random.Range(0,encounters.Length)];
              GenerateEnemy(temEncounter.Enemy.EnemyName, Random.Range(temEncounter.LevelMin,temEncounter.LevelMax+1));
            #endregion
        }

    }

    //将敌人登记到CurrentEnemies
    private void GenerateEnemy(string enemyName,int level)
    {
        for(int i = 0; i < allEnemies.Length; i++)
        {
            if (enemyName == allEnemies[i].EnemyName)
            {
                Enemy newEnemy = new Enemy();

                newEnemy.EnemyName = allEnemies[i].EnemyName;
                newEnemy.Level = level;
                float levelModifier = (LEVEL_MODIFIER * newEnemy.Level);

                newEnemy.MaxHealth = Mathf.RoundToInt(allEnemies[i].BaseHealth + (allEnemies[i].BaseHealth * levelModifier));
                newEnemy.CurrentHealth = newEnemy.MaxHealth;
                newEnemy.Strength = Mathf.RoundToInt(allEnemies[i].BaseStr + (allEnemies[i].BaseStr * levelModifier));
                newEnemy.Initiative = Mathf.RoundToInt(allEnemies[i].BaseInitiative + (allEnemies[i].BaseInitiative * levelModifier));
                newEnemy.EnemyVisualPrefab = allEnemies[i].EnemyVisualPrefab;

                currentEnemies.Add(newEnemy);
            }
        }
    }

    public List<Enemy> GetCurrentEnemies()
    {
        return currentEnemies;
    }
}

[System.Serializable]
public class Enemy
{
    public string EnemyName;
    public int Level;
    public int CurrentHealth;
    public int MaxHealth;
    public int Strength;
    public int Initiative;
    public GameObject EnemyVisualPrefab;
}

