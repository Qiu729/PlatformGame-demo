using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

// 玩家控制逻辑
public class Player2Controler : PlayerControler //MonoBehaviour是Unity脚本的基类，所有脚本都继承这个类
{

    //单例
    public static Player2Controler Instance;


    [Header("移动")]
    public float moveSpeed;
    public bool isFlip = false;
    [Header("跳跃")]
    public float jumpSpeed;
    public int jumpCount; //最大跳跃次数
    public bool isJumpPress;
    [Header("判断接触地面")]
    public Transform foot;
    public LayerMask Ground; //判断是否在地面上的图层
    public bool isOnGround;
    public bool isJump;
    public Transform onGround_1cm;
    public bool isOnGround_1cm;
    [Header("闪避")]
    public float DodgeDelay; //闪避冷却时间1s
    public float DodgeSpeed;
    public float _canDodge; //能够闪避的时间点
    public bool isDodgeState;// 是否处于闪避无敌帧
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
    public Vector2 direction; //攻击方向
    [Header("伤害")]
    public float attackDamge;

    //获取组件
    private SpriteRenderer sr;
    private Animator Anim;
    private Rigidbody2D rb;
    public GameObject arrowPrafab; //箭预制体

    private void Awake() {
        healthBar = GameObject.FindGameObjectWithTag("PlayerHealthBar");
        Instance = this;
        if (PlayerControler.isFirstLoad) {
            transform.position = PlayerStartPointManger.instance.GetStartPoint();
            PlayerControler.isFirstLoad = false;
        }
    }

    void Start() {
        sr = GetComponent<SpriteRenderer>();
        Anim = GetComponent<Animator>();
        rb = GetComponent<Rigidbody2D>();
    }
    void Update() {
        Handle_Move();
        Handle_Attack();
        CheckFall();
    }
    private void FixedUpdate() {
        isOnGround = Physics2D.OverlapCircle(foot.position, 0.2f, Ground);
        if (isOnGround) {
            isJump = false;
            jumpCount = 2;
        }
        Jump();
    }

    // 移动和跳跃和闪避
    void Handle_Move() {
        Move();
        UpdateJumpPress();
        //UpdateJumpAnim();
        Dodge();
    }

    void Move() {
        if (isAttackState == true) {
            return;
        }
        //获取输入
        float x = Input.GetAxis("Horizontal");
        //角色移动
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
                //Anim.SetBool(AnimHash.dash, true);
                rb.velocity = new Vector2(DodgeSpeed, rb.velocity.y);
            } else if (pressA) {
                //Anim.SetBool(AnimHash.dash, true);
                rb.velocity = new Vector2(-DodgeSpeed, rb.velocity.y);
            } else //默认的方向闪避
              {
                //Anim.SetBool(AnimHash.dodge, true);
                if (sr.flipX) {
                    rb.velocity = new Vector2(DodgeSpeed, rb.velocity.y);
                } else {
                    rb.velocity = new Vector2(-DodgeSpeed, rb.velocity.y);
                }
            }
        }
    }


    void Handle_Attack() {
        Attack();
    }

    void Attack() {
        if (isAttackState) {
            return;
        }
        bool isAttack = Input.GetMouseButtonDown(0); //鼠标左键按下。
        if (isAttack && Time.time >= StartAttact1_time + Attack1Interval) //进行第一次攻击
        {

            StartAttact1_time = Time.time;
            //计算方向
            Vector3 playerPosition = transform.position;
            playerPosition.y += 0.8f; //向上0.8米发射箭的位置对应
            direction = Camera.main.ScreenToWorldPoint(Input.mousePosition) - playerPosition; //鼠标位置减去玩家位置
            direction = direction.normalized; //标准化5.5
            if (direction.x < 0 && !isFlip) {
                transform.Rotate(0, 180, 0);
                isFlip = true;
            } else if (direction.x > 0 && isFlip) {
                transform.Rotate(0, 180, 0);
                isFlip = false;
            }

            //播放动画
            Anim.SetBool(AnimHash.attack1, true);

        }
    }

    void GenerateArrow() {
        //生成箭
        GameObject arrow = Instantiate(arrowPrafab) as GameObject;
        Vector2 arrowPosition = transform.position;
        arrowPosition.y += 0.8f;
        arrow.transform.position = arrowPosition;
        arrow.GetComponent<ArrowControler>().SetDirection(direction); //设置箭的角度
        float angle = Mathf.Atan2(direction.x, direction.y) * Mathf.Rad2Deg; //计算角度
    }

    //退出第一次普通攻击的动画
    void Quit_Attack1_Anim() {
        Anim.SetBool(AnimHash.attack1, false);
        Quit_Attack_State();
    }
    //进入攻击状态，在编辑器的动画关键帧中添加这个函数
    void Into_Attack_State() {
        isAttackState = true;
    }
    //退出攻击状态，在编辑器的动画关键帧中添加这个函数
    void Quit_Attack_State() {
        isAttackState = false;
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
        //重新加载场景
        SceneManager.LoadScene(ScenesHash.DieScene);
    }


    //检查是否掉出地图
    void CheckFall() {
        if (transform.position.y <= -10) {
            Die();
        }
    }

    public new void SetCurrHp(float amount) {
        healthBar.GetComponent<HelthBarControler>().InitialHealthBar(amount);
    }

    public override float GetCurrHp() {
        return healthBar.GetComponent<HelthBarControler>().currHP;
    }
};
