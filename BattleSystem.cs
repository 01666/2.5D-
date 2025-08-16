using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;
using TMPro;
using UnityEngine.SceneManagement;

public class BattleSystem : MonoBehaviour
{
    [SerializeField] private enum BattleState { Start,Selection,Battle,Won,Lost,Run}

    [Header("Battle State")]
    [SerializeField] private BattleState state;

    [Header("Spawn Points")]
    [SerializeField] private Transform[] partySpawnPoints;
    [SerializeField] private Transform[] enemySpawnPoints;

    [Header("Battlers")]
    [SerializeField] private List<BattleEntities> allBattlers = new List<BattleEntities>();
    [SerializeField] private List<BattleEntities> enemyBattlers = new List<BattleEntities> ();
    [SerializeField] private List<BattleEntities> playerBattlers = new List<BattleEntities> () ;

    [Header("UI")]
    [SerializeField] private GameObject[] enemySelectionButtons;
    [SerializeField] private GameObject battleMenu;
    [SerializeField] private GameObject enemySelectionMenu;
    [SerializeField] private TextMeshProUGUI actionText;
    [SerializeField] private GameObject bottomTextPopUp;
    [SerializeField] private TextMeshProUGUI bottomText;

    private PartyManager partyManager;
    private EnemyManager enemyManager;
    private int currentPlayer;

    private const string ACTION_MESSAGE = "'s Action";
    private const string WIN_MESSAGE = "Your party won the Battle";
    private const string LOSE_MESSAGE = "Your party has been defeated";
    private const string SUCCESFULLY_RAN_MESSAGE = "You Ran Away";
    private const string UNSUCCESFULLY_RAN_MESSAGE = "You Could not Run";
    private const int RUN_CHANCE =50;
    private const int TURN_DURATION = 2;
    void Start()
    {
        partyManager = FindFirstObjectByType<PartyManager>();
        enemyManager = FindFirstObjectByType<EnemyManager>();

        CreatePartyEntities();
        CreateEnemyEntities();

        ShowBattleMenu();
        DetermineBattleOrder();
        // AttackAction(allBattlers[0], allBattlers[1]);
        //ShowEnemyMenu();
    }
    
    private IEnumerator BattleRoutine()
    {
        enemySelectionMenu.SetActive(false);
        state = BattleState.Battle;
        bottomTextPopUp.SetActive(true);

        for(int i =0;i<allBattlers.Count;i++)
        {
            if (state==BattleState.Battle && allBattlers[i].CurrHealth > 0)
            {
                switch (allBattlers[i].BattleAction)
                {
                    case BattleEntities.Action.Attack:
                        yield return StartCoroutine(AttackRoutine(i));
                        break;
                    case BattleEntities.Action.Run:
                        yield return StartCoroutine(RunRoutine());
                        break;
                    default:
                        Debug.Log("Error incorrect action");
                        break;
                }
            }

        }

        RemoveDeadBattlers();

        if(state== BattleState.Battle)
        {
            bottomTextPopUp.SetActive(false);
            currentPlayer = 0;
            ShowBattleMenu();

        }

        yield return null;
    }

    private IEnumerator AttackRoutine(int i)
    {
        if (allBattlers[i].IsPlayer == true)
        {
            BattleEntities currAttacker = allBattlers[i];
            //  if (allBattlers[currAttacker.Target].IsPlayer==true||currAttacker.Target>=allBattlers.Count)
            if (allBattlers[currAttacker.Target].CurrHealth <=0 )
            {
                currAttacker.SetTarget(GetRandomEnemy());
            }

            BattleEntities currTarget = allBattlers[currAttacker.Target];
            AttackAction(currAttacker,currTarget);
            yield return new WaitForSeconds(TURN_DURATION);

            if(currTarget.CurrHealth <= 0)
            {
                bottomText.text = string.Format("{0} defeated {1}", currAttacker.Name, currTarget.Name);
                yield return new WaitForSeconds(TURN_DURATION);

                enemyBattlers.Remove(currTarget);
               // allBattlers.Remove(currTarget);

                if(enemyBattlers.Count <= 0)
                {
                    state = BattleState.Won;
                    bottomText.text = WIN_MESSAGE;
                    yield return new WaitForSeconds(TURN_DURATION);
                    SceneManager.LoadScene("OverworldScene");
                }
            }

        }

        if (i<allBattlers.Count&&allBattlers[i].IsPlayer == false)
        {
            BattleEntities currAttacker = allBattlers[i];
            currAttacker.SetTarget(GetRandomPartyMember());
            BattleEntities currTarget = allBattlers[currAttacker.Target];

            AttackAction(currAttacker,currTarget);
            yield return new WaitForSeconds(TURN_DURATION);

            if (currTarget.CurrHealth <=0)
            {
                bottomText.text = string.Format("{0} defeated {1}", currAttacker.Name, currTarget.Name);
                yield return new WaitForSeconds(TURN_DURATION);
                playerBattlers.Remove(currTarget);
                //allBattlers.Remove(currTarget);

                if(playerBattlers.Count<=0)
                {
                    state = BattleState.Lost;
                    bottomText.text = LOSE_MESSAGE;
                    yield return new WaitForSeconds(TURN_DURATION);
                    Debug.Log("Game Over");
                }
            }

        }
    }

    private IEnumerator RunRoutine()
    {
        if(state == BattleState.Battle)
        {
            if(Random.Range(1,101) >=RUN_CHANCE)
            {
                bottomText.text = SUCCESFULLY_RAN_MESSAGE;
                state = BattleState.Run;
                allBattlers.Clear();
                yield return new WaitForSeconds(TURN_DURATION);
                SceneManager.LoadScene("OverworldScene");
                yield break;
            }
            else
            {
                bottomText.text = UNSUCCESFULLY_RAN_MESSAGE;
                yield return new WaitForSeconds(TURN_DURATION);
            }
        }
    }

    #region 生成敌人和玩家 并排序
    private void CreatePartyEntities()
    {
        List<PartyMember> currentParty = new List<PartyMember>();
        currentParty = partyManager.GetAliveParty();

        for(int i = 0;i<currentParty.Count;i++)//遍历CurrentParty
        {
            BattleEntities tempEntity = new BattleEntities();//申明临时Entity

            tempEntity.SetEntityValues(currentParty[i].MemberName,
                               currentParty[i].CurrentHealth,
                               currentParty[i].MaxHealth,
                               currentParty[i].Initiative,
                               currentParty[i].Strength,
                               currentParty[i].Level, true);//赋值

            BattleVisuals tempBattleVisuals = Instantiate(currentParty[i].MemberBattleVisualPrefab,
                                              partySpawnPoints[i].position, Quaternion.identity).GetComponent<BattleVisuals>();//生成临时Visual预制体
            
            tempBattleVisuals.SetStartingValues(currentParty[i].CurrentHealth, currentParty[i].MaxHealth, currentParty[i].Level);//初始化Visual预制体的UI
            tempEntity.BattleVisuals = tempBattleVisuals;//将Visual赋值给临时Entity

            //入表
            allBattlers.Add(tempEntity);
            playerBattlers.Add(tempEntity);
        }
    }
    private void CreateEnemyEntities()
    {
        List<Enemy> currentEnemies = new List<Enemy>();
        currentEnemies = enemyManager.GetCurrentEnemies();

        for(int i = 0; i<currentEnemies.Count;i++)//遍历CurrentEnemies
        {
            BattleEntities tempEntity = new BattleEntities();//申明临时Entity

            tempEntity.SetEntityValues(currentEnemies[i].EnemyName,
                               currentEnemies[i].CurrentHealth,
                               currentEnemies[i].MaxHealth,
                               currentEnemies[i].Initiative,
                               currentEnemies[i].Strength,
                               currentEnemies[i].Level, false);//赋值

            BattleVisuals tempBattleVisuals = Instantiate(currentEnemies[i].EnemyVisualPrefab,
                                              enemySpawnPoints[i].position, Quaternion.identity).GetComponent<BattleVisuals>();//生成临时Visual预制体

            tempBattleVisuals.SetStartingValues(currentEnemies[i].MaxHealth, currentEnemies[i].MaxHealth, currentEnemies[i].Level);//初始化Visual预制体的UI
            tempEntity.BattleVisuals = tempBattleVisuals;//将Visual赋值给临时Entity

            //入表
            allBattlers.Add(tempEntity);
            enemyBattlers.Add(tempEntity);
        }
    }
    private void RemoveDeadBattlers()
    {
        for(int i =0;i<allBattlers.Count;i++)
        {
            if (allBattlers[i].CurrHealth <= 0)
            {
                allBattlers.RemoveAt(i);
            }
        }
    }
    private void DetermineBattleOrder()
    {
        allBattlers.Sort((bi1, bi2) => -bi1.Initiative.CompareTo(bi2.Initiative));//根据Initiative排序
    }
    #endregion

    #region 菜单的显示切换 按钮的设置
    public void ShowBattleMenu()
    {
        actionText.text = playerBattlers[currentPlayer].Name+ ACTION_MESSAGE;
        battleMenu.SetActive(true);
    }
    public void ShowEnemyMenu()    //通过AttackMenu中的Attack按钮调用
    {
        battleMenu.SetActive(false);
        enemySelectionMenu.SetActive(true);
        SetEnemySelectionButtons();
    }

    private void SetEnemySelectionButtons()
    {
        for(int i = 0;i<enemySelectionButtons.Length;i++)//遍历所有按钮每次进入的时候先让他们失活
        {
            enemySelectionButtons[i].SetActive(false);
        }
        for(int i = 0;i< enemyBattlers.Count; i++)
        {
            TextMeshProUGUI tmp = enemySelectionButtons[i].GetComponentInChildren<TextMeshProUGUI>();
            tmp.text = enemyBattlers[i].Name+"(Level:"+enemyBattlers[i].Level+")";
            enemySelectionButtons[i].SetActive(true);//修改名字后再显示
        }
    }
    #endregion

    #region 战斗功能
    public void SelectEnemy(int currentEnemy)//通过SelectionMenu中的Enemy按钮调用 currentEnemy用于标记攻击敌人在数组中的位置
    {
        //currentPlayer为全局变量 标记玩家在当前数组中的位置
        BattleEntities currentPlayerEntity = playerBattlers[currentPlayer];
        currentPlayerEntity.SetTarget(allBattlers.IndexOf(enemyBattlers[currentEnemy]));//设置Player的Target

        currentPlayerEntity.BattleAction = BattleEntities.Action.Attack;//切换当前玩家实体的状态
        currentPlayer++;//切换下一个玩家

        if(currentPlayer >= playerBattlers.Count)//没其他玩家了 开始攻击
        {
            StartCoroutine(BattleRoutine());
           
        }
        else//还有玩家 再次显示BattleMenu
        {
            enemySelectionMenu.SetActive(false);
            ShowBattleMenu();
        }

    }

    private void AttackAction(BattleEntities currAttacker,BattleEntities currTarget)
    {
        int damage = currAttacker.Strength;
        currAttacker.BattleVisuals.PlayAttackAnimation();
        currTarget.CurrHealth -= damage;
        currTarget.BattleVisuals.PlayHitAnimation();
        currTarget.UpdateUI();
        bottomText.text = string.Format("{0} attacks {1} for {2} damage",currAttacker.Name,currTarget.Name,damage);
        SaveHealth();
    }

    private int GetRandomPartyMember()
    {
        List<int> partyMembers = new List<int>();

        for(int i = 0; i < allBattlers.Count; i++)
        {
            if (allBattlers[i].IsPlayer==true)
            {
                partyMembers.Add(i);
            }
        }
        return partyMembers[Random.Range(0, partyMembers.Count)];
    }
    private int GetRandomEnemy()
    {
        List<int> enemies = new List<int>();

        for (int i = 0; i < allBattlers.Count; i++)
        {
            if (allBattlers[i].IsPlayer == false)
            {
                enemies.Add(i);
            }
        }
        return enemies[Random.Range(0, enemies.Count)];
    }

    private void SaveHealth()
    {
        for(int i = 0; i < playerBattlers.Count; i++)
        {
            partyManager.SaveHealth(i, playerBattlers[i].CurrHealth);
        }
    }
    #endregion

    public void SelectRunAction()
    {
        state = BattleState.Selection;
        //currentPlayer为全局变量 标记玩家在当前数组中的位置
        BattleEntities currentPlayerEntity = playerBattlers[currentPlayer];

        currentPlayerEntity.BattleAction = BattleEntities.Action.Run;//切换当前玩家实体的状态为逃跑

        battleMenu.SetActive(false);

        currentPlayer++;//切换下一个玩家

        if (currentPlayer >= playerBattlers.Count)//没其他玩家了 开始攻击
        {
            StartCoroutine(BattleRoutine());

        }
        else//还有玩家 再次显示BattleMenu
        {
            enemySelectionMenu.SetActive(false);
            ShowBattleMenu();
        }

    }
}


