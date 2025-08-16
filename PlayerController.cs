using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerController : MonoBehaviour
{
    [SerializeField] private int speed;
    private Vector3 movement;

    private int stepsInGrass;
    [SerializeField] private int minStepsToEncounter;
    [SerializeField] private int maxStepsToEncounter;
    private int stepsToEncounter;
    private bool moveInGrass;
    private float stepTimer;
    private const float timePerStep = 0.5f;
    public LayerMask grassLayer;

    private PlayerControls playerControls;
    private Animator animator;
    private SpriteRenderer spriteRenderer;
    private Rigidbody rb;
    private PartyManager partyManager;

    private const string IS_WALK_PARAM = "IsWalk";
    private const string BATTLE_SCENE = "BattleScene";

    private void Awake()
    {
        playerControls = new PlayerControls();
        rb = GetComponent<Rigidbody>();
        animator = GetComponentInChildren<Animator>();
        spriteRenderer = GetComponentInChildren<SpriteRenderer>();

        CalculateStepsToNextEncounter();
    }
    private void OnEnable()
    {
        playerControls.Enable();
    }
    private void Start()
    {
        partyManager = FindFirstObjectByType<PartyManager>();
        //只要PartyManager记录的位置不为0就切换到他记录的位置
        if(partyManager.GetPosition() != Vector3.zero)
        {
            transform.position = partyManager.GetPosition();
        }
    }

    private void Update()
    {
        #region 获取移动向量 改变动画状态机型号 
        float x = playerControls.Player.Move.ReadValue<Vector2>().x;
        float z = playerControls.Player.Move.ReadValue<Vector2>().y;

        movement = new Vector3(x, 0, z).normalized;

        animator.SetBool(IS_WALK_PARAM, movement!=Vector3.zero);

        if (x != 0 && x < 0)
        {
            spriteRenderer.flipX = true;
        }
        if(x != 0 && x > 0)
        {
            spriteRenderer.flipX = false;
        }
        #endregion
    }
    private void FixedUpdate()
    {
        rb.MovePosition(transform.position+movement*speed*Time.fixedDeltaTime);//移动角色

        #region 草丛检测是否切换场景 partyManager记录位置
        Collider[] colliders = Physics.OverlapSphere(transform.position,1,grassLayer);
        moveInGrass = colliders.Length != 0 && movement != Vector3.zero;
        
        if(moveInGrass==true)
        {
            stepTimer += Time.fixedDeltaTime;
            if(stepTimer > timePerStep)
            {
                stepsInGrass++;
                stepTimer = 0;

                if (stepsInGrass >= stepsToEncounter)
                {
                    partyManager.SetPosition(transform.position);
                    SceneManager.LoadScene(BATTLE_SCENE);
                }
            }
        }
        #endregion
    }

    private void CalculateStepsToNextEncounter()
    {
        stepsToEncounter=Random.Range(minStepsToEncounter,maxStepsToEncounter);
    }

    public void SetOverworldVisuals(Animator animator,SpriteRenderer spriteRenderer)
    {
        this.animator = animator;
        this.spriteRenderer = spriteRenderer;
    }
}
