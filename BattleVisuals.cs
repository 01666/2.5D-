using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class BattleVisuals : MonoBehaviour  //游戏中实际看到的Actor 自带影子 血条 名字、等级的Text
{
    [SerializeField] private Slider healthBar;
    [SerializeField] private TextMeshProUGUI levelText;
    private Animator animator;

    private int currentHealth;
    private int maxHealth;
    private int level;

    private const string LEVEL_ABB = "Lvl: ";
    private const string IS_ATTACK_PARAM = "IsAttack";
    private const string IS_HIT_PARAM  = "IsHit";
    private const string IS_DEAD_PARAM = "IsDead";


    private void Awake()
    {
        animator = GetComponent<Animator>();
    }
    private void Start()
    {
    }

    public void SetStartingValues(int currentHealth,int maxHealth,int level)
    {
        this.currentHealth = currentHealth;
        this.maxHealth = maxHealth;
        this.level = level;
        levelText.text = LEVEL_ABB + this.level.ToString();
        UpdateHealthBar();
    }

    public void ChangeHealth(int currentHealth)
    {
        this.currentHealth = currentHealth;

        //if health < 0 ...
        if (currentHealth < 0)
        {
            PlayDeadAnimation();
            Destroy(gameObject, 3f);
        }
        UpdateHealthBar();
    }
    public void UpdateHealthBar()
    {
        healthBar.maxValue = maxHealth;
        healthBar.value = currentHealth;
    }

    public void PlayAttackAnimation()
    {
        animator.SetTrigger(IS_ATTACK_PARAM);
    }
    public void PlayHitAnimation()
    {
        animator.SetTrigger(IS_HIT_PARAM);
    }
    public void PlayDeadAnimation()
    {
        animator.SetTrigger(IS_DEAD_PARAM);
    }
}
