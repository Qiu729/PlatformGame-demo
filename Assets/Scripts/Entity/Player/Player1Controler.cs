using System;
using System.Collections;
using System.Collections.Generic;
using System.Net.WebSockets;
using Unity.VisualScripting;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;

// 玩家控制逻辑
public class Player1Controler : PlayerControler {
    //单例
    public static Player1Controler Instance;

    [Header("移动")]
    public float moveSpeed;
    public bool isFlip = false;
    [Header("跳跃")]
    public float jumpSpeed;
    public int jumpCount; //二段跳跃次数
    public bool isJumpPress;
    [Header("判断接触地面")]
    public Transform foot;
    public LayerMask GroundLayer;
    public LayerMask NPCLayer;
    private LayerMask checkLayer; //判断是否在地面上的图层
    public bool isOnGround;
    public bool isJump;
    public Transform onGround_1cm;
    public bool isOnGround_1cm;
    [Header("闪避")]
    public float DodgeDelay; //闪避冷却1s
    public float DodgeSpeed;
    public float _canDodge; //能够闪避的时间点
    public bool isDodgeState;// 是否处于闪避的帧
    [Header("攻击")]
    public float Attack1Interval; //第一次攻击的攻击冷却
    public float StartAttact1_time; //开始第一次攻击的时间
    public float StartCheck_Attack2_Time;
    public float Attack2Interval;
    public bool isAttackState;
    public float StartCheck_DashAttack_Time;
    public float DashAttackInterval;
    public float DownAttackSpeed;
    public float UpAttackSpeed;
    [Header("攻击伤害")]
    public float baseDamge; //基础伤害,用于计算其他伤害
    private float attack1Damge;
    private float attack2Damge;
    private float upAttackDamge;
    private float downAttackDamge;
    private float sAttackDamge;
    private float dashAttackDamge;
    [Header("音效设置")]
    private AudioSource audioSource;
    public AudioClip attackAudio;
    [Header("角色属性")]
    public int playerLevel = 1;
    public int Vitality = 1; //生命加点
    public int Strength = 1; //力量加点


    public enum AttackType {
        attack1,
        attack2,
        upAttack,
        downAttack,
        sAttack,
        dashAttack
    }
    AttackType attackType; //枚举攻击类型

    //[Header("血条")]
    //用于更新血条
    //public new GameObject healthBar;

    [Header("伤害显示管理(由脚本初始化)")]
    public GameObject poptextManger;

    //获取组件
    private SpriteRenderer sr;
    private Animator Anim;
    private Rigidbody2D rb;

    private void Awake() {

        //获取组件
        healthBar = GameObject.FindGameObjectWithTag("PlayerHealthBar");
        sr = GetComponent<SpriteRenderer>();
        Anim = GetComponent<Animator>();
        rb = GetComponent<Rigidbody2D>();
        audioSource = GetComponent<AudioSource>();
        poptextManger = GameObject.FindGameObjectWithTag("PopText");
        checkLayer = GroundLayer | NPCLayer;

        Instance = this;

        //获取Audios
        //attackAudio = GameObject.FindGameObjectWithTag("Audios")?.GetComponent<Audios>().playerAttackAudio;

    }

    void Start() {
        //设置初始位置，需要在Awke执行之后才能执行，所以放在Start
        if (PlayerControler.isFirstLoad) {
            transform.position = PlayerStartPointManger.instance.GetStartPoint();
            PlayerControler.isFirstLoad = false;
        }
        // 初始化攻击伤害
        UpdateAttackDamge();
    }
    void Update() {
        Handle_Move();
        Handle_Attack();
        CheckFall();
    }
    private void FixedUpdate() {
        isOnGround = Physics2D.OverlapCircle(foot.position, 0.2f, checkLayer);
        if (isOnGround) {
            isJump = false;
            jumpCount = 2;
        }
        Jump();
    }

    // 移动和跳跃的处理
    void Handle_Move() {
        Move();
        UpdateJumpPress();
        UpdateJumpAnim();
        Dodge();
    }
    void Move() {
        if (isAttackState == true) {
            return;
        }
        //获取输入
        float x = Input.GetAxis("Horizontal");
        //进行移动
        transform.Translate(Vector2.right * x * moveSpeed * Time.deltaTime, Space.World);
        //左右翻转
        if (x < 0 && !isFlip) {
            transform.Rotate(0, 180, 0);
            isFlip = true;
        } else if (x > 0 && isFlip) {
            transform.Rotate(0, 180, 0);
            isFlip = false;
        }
        //改变状态
        Anim.SetFloat(AnimHash.run, Mathf.Abs(x * moveSpeed));
    }

    void UpdateJumpPress() {
        if (Input.GetButtonDown("Jump") && jumpCount > 0) {
            isJumpPress = true;
        }
    }
    void UpdateJumpAnim() {
        if (isOnGround) {
            Anim.SetBool(AnimHash.jump, false);
        } else {
            Anim.SetBool(AnimHash.jump, true);
        }
    }
    void Jump() {
        //跳跃
        if (isJumpPress) {//isOnGround && 
            jumpCount--;
            rb.velocity = new Vector2(rb.velocity.x, jumpSpeed);
            isJumpPress = false;
            isJump = true;
        } else if (isJumpPress && jumpCount > 0 && isJump) {
            jumpCount--;
            rb.velocity = new Vector2(rb.velocity.x, jumpSpeed);
            isJumpPress = false;
        }
    }
    void Dodge() {
        bool isDodge = Input.GetKeyDown(KeyCode.LeftShift);
        bool pressD = Input.GetKey(KeyCode.D);
        bool pressA = Input.GetKey(KeyCode.A);
        if (isDodge && Time.time >= _canDodge) {
            _canDodge = Time.time + DodgeDelay;
            if (pressD) {
                Anim.SetBool(AnimHash.dash, true);
                rb.velocity = new Vector2(DodgeSpeed, rb.velocity.y);
            } else if (pressA) {
                Anim.SetBool(AnimHash.dash, true);
                rb.velocity = new Vector2(-DodgeSpeed, rb.velocity.y);
            } else //默认的方向闪避
              {
                Anim.SetBool(AnimHash.dodge, true);
                if (sr.flipX) {
                    rb.velocity = new Vector2(DodgeSpeed, rb.velocity.y);
                } else {
                    rb.velocity = new Vector2(-DodgeSpeed, rb.velocity.y);
                }
            }
        }
    }
    void Into_DogeState() {
        isDodgeState = true;
        gameObject.layer = LayerMask.NameToLayer("PlayerDodge");
    }
    void Quit_DogeState() {
        gameObject.layer = LayerMask.NameToLayer("Player");

        isDodgeState = false;
    }
    void Quit_Dash_Anim() {
        Anim.SetBool(AnimHash.dash, false);
    }
    void Quit_Dodge_Anim() {
        Anim.SetBool(AnimHash.dodge, false);

    }

    void Handle_Attack() {
        Attack();
        Check_DownAttack();
        Check_Attack2();
        Check_DashAttack();
        Quit_DownAttack_Anim();
    }

    //普通攻击，上挑攻击，下劈攻击
    void Attack() {
        if (isAttackState) {
            return;
        }
        bool isAttack = Input.GetKeyDown(KeyCode.J) || Input.GetMouseButtonDown(0); //J键攻击
        bool isUpAttack = Input.GetKey(KeyCode.W);
        bool is_sAttack = Input.GetKey(KeyCode.S);
        if (isAttack && Time.time >= StartAttact1_time + Attack1Interval) //进行第一次攻击
        {
            if (isUpAttack) {
                Anim.SetBool(AnimHash.upAttack, true);
                attackType = AttackType.upAttack;
            } else if (is_sAttack && isOnGround) {
                Anim.SetBool(AnimHash.sAttack, true);
                attackType = AttackType.sAttack;
            } else {
                Anim.SetBool(AnimHash.attack1, true);
                StartAttact1_time = Time.time;
                attackType = AttackType.attack1;
            }

            // 播放攻击音效
            PlayAttackAudio();
        }

    }

    //退出第一次普通攻击的动画
    void Quit_Attack1_Anim() {
        Anim.SetBool(AnimHash.attack1, false);
        isAttackState = false;
    }

    //进入第二次攻击的动画
    void Into_Attack2_Anim() {
        StartCheck_Attack2_Time = Time.time;
    }

    //判断能否将第一次普通攻击连接到第二次普通攻击
    void Check_Attack2() {
        bool isAttack = Input.GetKeyDown(KeyCode.J) || Input.GetMouseButtonDown(0);
        if (Time.time >= StartCheck_Attack2_Time && Time.time < StartCheck_Attack2_Time + Attack2Interval && isAttack) {
            Anim.SetBool(AnimHash.attack2, true);
            attackType = AttackType.attack2;
        }
    }

    //退出第二次普通攻击的动画
    void Quit_Attack2_Anim() {
        Anim.SetBool(AnimHash.attack2, false);
        Quit_Attack1_Anim();
    }

    //退出下劈攻击的动画
    void Quit_sAttack_Anim() {
        Anim.SetBool(AnimHash.sAttack, false);
        Quit_Attack_State();
    }

    //退出上挑攻击的动画
    void Quit_upAttack_Anim() {
        Anim.SetBool(AnimHash.upAttack, false);
        Quit_Attack_State();
    }

    //检查是否触发冲刺攻击
    void Check_DashAttack() {
        bool isAttack = Input.GetKeyDown(KeyCode.J) || Input.GetMouseButtonDown(0);
        if (Time.time >= StartCheck_DashAttack_Time && Time.time < StartCheck_DashAttack_Time + DashAttackInterval && isAttack) {
            Anim.SetBool(AnimHash.dash, false);
            Anim.SetBool(AnimHash.dashAttack, true);
            attackType = AttackType.dashAttack;
        }
    }

    //从Dash攻击进入冲刺攻击的动画
    void Into_DashAttack_Anim() {
        StartCheck_DashAttack_Time = Time.time;
    }

    //退出冲刺攻击的动画
    void Quit_DashAttack_Anim() {
        Anim.SetBool(AnimHash.dashAttack, false);
        Quit_Attack1_Anim();
    }

    //检查是否触发下劈
    void Check_DownAttack() {
        bool isDownAttack = (Input.GetKeyDown(KeyCode.J) || Input.GetMouseButtonDown(0)) && Input.GetKey(KeyCode.S);
        if (!isOnGround && isDownAttack) {
            Anim.SetBool(AnimHash.downAttack, true);
            attackType = AttackType.downAttack;
            Anim.SetBool(AnimHash.attack1, false);
            rb.velocity = new Vector2(rb.velocity.x, -DownAttackSpeed); //向下加速的效果
        }
    }

    //退出下劈的第一段动画
    void Quit_DownAttack_Anim() {
        if (!Anim.GetBool(AnimHash.downAttack)) {
            return;
        }
        isOnGround_1cm = Physics2D.OverlapCircle(onGround_1cm.position, 0.5f, checkLayer);
        if (isOnGround_1cm) {
            Anim.SetBool(AnimHash.downAttack, false);
            Anim.SetBool(AnimHash.downAttack2, true);
            Quit_Attack_State();
        }
    }

    //退出下劈的第二段动画
    void Quit_DownAttack2_Anim() {
        Anim.SetBool(AnimHash.downAttack2, false);
        Quit_Attack_State();
    }

    //进入攻击状态
    void Into_Attack_State() {
        isAttackState = true;
    }
    //退出攻击状态
    void Quit_Attack_State() {
        isAttackState = false;
    }

    //碰撞检测
    private void OnTriggerEnter2D(Collider2D collision) {
        //判断攻击类型设定伤害数值
        //Debug.Log($"攻击类型{attackType}");
        float attackDamge = 0f;
        switch (attackType) {
            case AttackType.attack1:
                attackDamge = attack1Damge;
                break;
            case AttackType.attack2:
                attackDamge = attack2Damge;
                break;
            case AttackType.upAttack:
                attackDamge = upAttackDamge;
                break;
            case AttackType.downAttack:
                attackDamge = downAttackDamge;
                break;
            case AttackType.sAttack:
                attackDamge = sAttackDamge;
                break;
            case AttackType.dashAttack:
                attackDamge = dashAttackDamge;
                break;
        }


        if (collision.CompareTag("Enemy")) {

            //Debug.Log($"攻击到{collision.name}");

            var slime = collision.GetComponent<SlimeControler>();
            if (slime != null) {

                slime.Hurt(attackDamge);

                //显示伤害
                Vector2 slimePosition = slime.transform.position;
                poptextManger.GetComponent<Popuptext>().Popup(slimePosition, attackDamge);

            }
            var trunk = collision.GetComponent<TrunkControler>();
            if (trunk != null) {
                trunk.Hurt(attackDamge);

                //显示伤害
                Vector2 trunkPosition = trunk.transform.position;
                poptextManger.GetComponent<Popuptext>().Popup(trunkPosition, attackDamge);

            }
            var slimeBoss = collision.GetComponent<SlimeBoss>();
            if (slimeBoss != null) {
                slimeBoss.Hurt(attackDamge);

                //显示伤害
                Vector2 slimeBossPosition = slimeBoss.transform.position;
                poptextManger.GetComponent<Popuptext>().Popup(slimeBossPosition, attackDamge);

            }
            var scarecrow = collision.GetComponent<Scarecrow>();
            if (scarecrow != null) {
                scarecrow.Hurt(attackDamge);

                //显示伤害
                Vector2 scarecrowPosition = scarecrow.transform.position;
                poptextManger.GetComponent<Popuptext>().Popup(scarecrowPosition, attackDamge);

            }
        }

    }

    public override void Hurt(float amount) {
        if (isDodgeState) {
            return;
        }
        healthBar.GetComponent<HelthBarControler>().Decrease_Hp(amount);
        if (healthBar.GetComponent<HelthBarControler>().currHP <= 0) {
            Die();
        }
    }

    void Die() {
        //处理死亡逻辑
        string currentLevel = SceneManager.GetActiveScene().name;
        PlayerPrefs.SetString("LastDeathLevel", currentLevel);
        PlayerPrefs.Save();
        SceneManager.LoadScene(ScenesHash.DieScene);
    }

    //检查是否掉出地图
    void CheckFall() {
        if (transform.position.y <= -67) {
            Die();
        }
    }

    public new void SetCurrHp(float amount) {
        healthBar.GetComponent<HelthBarControler>().InitialHealthBar(amount);
    }

    //public override Transform GetPlayerTransform() {
    //    return transform;
    //}

    public override float GetCurrHp() {
        return healthBar.GetComponent<HelthBarControler>().currHP;
    }

    public void PlayAttackAudio() {
        //播放攻击音效，在动画中调用

        audioSource.clip = attackAudio;
        audioSource.Play();
    }

    public override float GetBaseAttack() {
        return baseDamge;
    }
    public override void SetBaseAttack(float amount) {
        this.baseDamge = amount;
        UpdateAttackDamge();
    }

    private void UpdateAttackDamge() {
        // 更新basedamge或者角色初始化的时候调用，更新各个攻击的伤害值
        attack1Damge = baseDamge * 1f;
        attack2Damge = baseDamge * 3;
        upAttackDamge = baseDamge * 3;
        downAttackDamge = baseDamge * 3;
        sAttackDamge = baseDamge * 4;
        dashAttackDamge = baseDamge * 4;
    }

};
