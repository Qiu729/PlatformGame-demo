using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

// 玩家控制逻辑
public class Player3Controler : PlayerControler //MonoBehaviour是Unity脚本的基类，所有脚本都继承这个类
{

    //单例
    public static Player3Controler Instance;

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
    public Vector2 direction; //攻击方向
    [Header("攀爬能力")]
    public LayerMask wallMask; // 能够攀爬的墙壁图层
    public bool isFaceWall; // 是否面朝墙壁
    public bool isClimbing; // 是否正在攀爬

    //获取组件
    private SpriteRenderer sr;
    private Animator Anim;
    private Rigidbody2D rb;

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
        CheckFall();
        Climb();
    }
    private void FixedUpdate() {
        isOnGround = Physics2D.OverlapCircle(foot.position, 0.2f, Ground);
        if (isOnGround) {
            isJump = false;
            jumpCount = 2;
        }
        Jump();
    }
    void Handle_Move() {
        // 移动和跳跃和闪避
        Move();
        UpdateJumpPress();
        UpdateJumpAnim();
        Dodge();
    }
    void Move() {
        if (isClimbing) {
            // 攀爬时移动逻辑不在这里处理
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
        if (isClimbing) {
            // 攀爬时跳跃逻辑不在这里处理
            return;
        }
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
    void UpdateJumpAnim() {
        if (isOnGround) {
            Anim.SetBool(AnimHash.jump, false);
        } else {
            Anim.SetBool(AnimHash.jump, true);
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

    void CheckFall() {
        //检查是否掉出地图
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

    private bool isCatchWall() {
        // 检查玩家是否在面朝墙壁的方向上按下了同方向的移动键
        if (this.transform.forward.z > 0) {
            // 面向右边
            return Input.GetAxis("Horizontal") > 0;
        } else {
            // 面向左边
            return Input.GetAxis("Horizontal") < 0;
        }
    }

    private bool isClimbJump() {
        // 是否触发蹬墙跳跃
        if (this.transform.forward.z > 0) {
            // 面向右边
            return Input.GetKeyUp(KeyCode.Space) && Input.GetAxis("Horizontal") < 0;
        } else {
            // 面向左边
            return Input.GetKeyUp(KeyCode.Space) && Input.GetAxis("Horizontal") > 0;
        }
    }

    private void Climb() {
        if (isOnGround) {
            // 在地面上时不会攀附在墙上
            return;
        }
        if (Physics2D.Raycast(this.transform.position, this.transform.forward, 0.7f, wallMask)) {
            isFaceWall = true;
            if (isCatchWall()) {
                // 如果面朝墙壁而且按住同方向的移动键，那么就攀附在墙上
                isClimbing = true;
                rb.velocity = Vector2.zero; // 停止垂直位移
                rb.gravityScale = 0;
                jumpCount = 1; // 给一个跳跃机会,不然无法多次蹬墙跳跃，可能解除了攀爬状态之后jump()里面同步处理了跳跃，所以会跳跃次数会自减
                if (isClimbJump()) {
                    rb.velocity = new Vector2(rb.velocity.x, jumpSpeed);
                    isClimbing = false; // 解除攀爬状态，让玩家可以水平移动
                }
            } else {
                isClimbing = false;
                rb.gravityScale = 1;
            }
        } else {
            isFaceWall = false;
        }
    }

};
