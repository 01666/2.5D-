using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable] 
public class Encounter //记录遭遇的敌人 包含最高最低等级 
{
    public EnemyInfo Enemy;
    public int LevelMin;
    public int LevelMax;
}
