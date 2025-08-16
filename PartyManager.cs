using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PartyManager : MonoBehaviour
{
    [SerializeField] private PartyMemberInfo[] allMembers;
    [SerializeField] private List<PartyMember> currentParty;
    [SerializeField] private PartyMemberInfo defaultPartyMember;

    private Vector3 playerPosition;
    private static GameObject instance;

    private void Awake()
    {
        #region 设置单例 标记DontDestroyOnLoad 添加成员入队
        if (instance != null)
        {
            Destroy(gameObject);
        }
        else
        {
            instance = gameObject;
            AddMemberToParty(defaultPartyMember.MemberName);
        }

        DontDestroyOnLoad(gameObject);
        #endregion
    }

    public void AddMemberToParty(string memberName)
    {
        for(int i = 0; i < allMembers.Length; i++)
        {
            if (allMembers[i].MemberName == memberName)
            {
                PartyMember newPartyMember = new PartyMember();

                #region 设置属性Party成员属性 添加入表
                newPartyMember.MemberName = allMembers[i].MemberName;
                newPartyMember.Level = allMembers[i].StartingLevel;
                newPartyMember.CurrentHealth = allMembers[i].BaseHealth;
                newPartyMember.MaxHealth = newPartyMember.CurrentHealth;
                newPartyMember.Strength = allMembers[i].BaseStr;
                newPartyMember.Initiative = allMembers[i].BaseInitiative;
                newPartyMember.MemberBattleVisualPrefab = allMembers[i].MemberBattleVisualPrefab;
                newPartyMember.MemberOverworldPrefab = allMembers[i].MemberOverworldPrefab;

                currentParty.Add(newPartyMember);
                #endregion
            }
        }
    }

    public List<PartyMember> GetAliveParty()
    {
        List<PartyMember> aliveParty = new List<PartyMember>();
        aliveParty = currentParty;
        for(int i =0; i< aliveParty.Count; i++)
        {
            if (aliveParty[i].CurrentHealth <= 0)
            {
                aliveParty.RemoveAt(i);
            }
        }
        return aliveParty;
    }
    public List<PartyMember> GetCurrentParty()
    {
        return currentParty;
    }

    #region 退出战斗时保存改变后的生命值
    public void SaveHealth(int partyMember,int health)
    {
        currentParty[partyMember].CurrentHealth = health;
    }
    #endregion

    #region 切换场景前的位置记录&读取
     public void SetPosition(Vector3 position)
     {
         playerPosition = position;
     }

     public Vector3 GetPosition()
     {
        return playerPosition;
     }
    #endregion

}
[System.Serializable]
public class PartyMember
{
    public string MemberName;
    public int Level;
    public int CurrentHealth;
    public int MaxHealth;
    public int Strength;
    public int Initiative;
    public int CurrExp;
    public int MaxExp;
    public GameObject MemberBattleVisualPrefab;
    public GameObject MemberOverworldPrefab;
}
