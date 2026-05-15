using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

/// <summary>
/// 树干控制器
/// 控制树干的移动、攻击和受伤等行为
/// </summary>
public class TrunkControler : Enemy {

    public Transform playerPosition;
    [Header("攻击")]
    public float attackDamage; //攻击力
    public float attackRangeX; //攻击范围
    public float attackRangeY; //攻击范围
    public float attackDelay; //攻击冷却
    public float lastAttackTime; //上一次攻击的时间
    public GameObject bullet; //子弹预制体
    public bool isattackState; //是否在攻击状态

    [Header("移动")]
    public bool isWander = true; //是否巡逻
    public Vector3 wanderPoint; //巡逻的中心点
    public float wanderRange; //巡逻的半径
    public bool moveDirection = false; //移动方向 false: Left, true: Right
    public float moveSpeed; //移动速度

    [Header("血条")]
    public GameObject healthBar;

    [Header("受伤")]
    public bool isHurtState;
    public float hurtForce_x;
    public float hurtForce_y;

    private SpriteRenderer sr;
    private Animator animator;
    private Rigidbody2D rb;

    // Start is called before the first frame update
    void Start() {
        sr = GetComponent<SpriteRenderer>();
        animator = GetComponent<Animator>();
        rb = GetComponent<Rigidbody2D>();
        ReGetPlayerPosition();
        wanderPoint = transform.position;
        if (isWander) {
            animator.SetBool(AnimHash.run, true);
        } else {
            animator.SetBool(AnimHash.run, false);
        }
        lastAttackTime = 0;
    }

    // Update is called once per frame
    void Update() {
        ReGetPlayerPosition();
        AttackPlayer();
        Wander();
    }

    /// <summary>
    /// 巡逻行为
    /// </summary>
    void Wander() {
        if (!isWander || isattackState) {
            return;
        }

        if (moveDirection) {
            // 向右移动
            sr.flipX = true;
            transform.Translate(Vector2.right * moveSpeed * Time.deltaTime, Space.World);
            if (transform.position.x >= wanderPoint.x + wanderRange) { //走到巡逻范围右边就回头转向
                moveDirection = false;
            }
        } else {
            // 向左移动
            sr.flipX = false;
            transform.Translate(Vector2.right * -moveSpeed * Time.deltaTime, Space.World);
            if (transform.position.x <= wanderPoint.x - wanderRange) {
                moveDirection = true;
            }
        }
    }

    /// <summary>
    /// 进入攻击状态
    /// </summary>
    void Into_AttackState() {
        animator.SetBool(AnimHash.run, false);
        animator.SetBool(AnimHash.attack, true);
        isattackState = true;
    }

    /// <summary>
    /// 退出攻击状态
    /// </summary>
    void Quit_AttackState() {
        isattackState = false;
        animator.SetBool(AnimHash.attack, false);
        if (isWander) {
            animator.SetBool(AnimHash.run, true);
        }
    }

    /// <summary>
    /// 进入受伤状态
    /// </summary>
    void Into_HurtState() {
        animator.SetBool(AnimHash.run, false);
        animator.SetBool(AnimHash.hurt, true);
        isHurtState = true;
    }

    /// <summary>
    /// 退出受伤状态
    /// </summary>
    void Quit_HurtState() {
        isHurtState = false;
        animator.SetBool(AnimHash.hurt, false);
        if (isWander) {
            animator.SetBool(AnimHash.run, true);
        }
    }

    /// <summary>
    /// 攻击玩家
    /// </summary>
    void AttackPlayer() {
        //判断在不在攻击范围内
        if (Mathf.Abs(playerPosition.position.x - transform.position.x) > attackRangeX || Mathf.Abs(playerPosition.position.y - transform.position.y) > attackRangeY) {
            return;
        }
        //调整朝向
        if (playerPosition.position.x - transform.position.x > 0) {
            sr.flipX = true;
        } else {
            sr.flipX = false;
        }
        //发射子弹
        if (lastAttackTime + attackDelay <= Time.time) {
            lastAttackTime = Time.time;
            Into_AttackState();
            GameObject bullet_clone = Instantiate(bullet) as GameObject;
            var bulletControler = bullet_clone.GetComponent<bulletControler>();
            bulletControler.transform.position = transform.position;
            bulletControler.SetAttackDamage(attackDamage);
            if (playerPosition.position.x - transform.position.x < 0) {
                bulletControler.speed *= -1f;
            }
        }
    }

    /// <summary>
    /// 处理死亡
    /// </summary>
    void Die() {
        // 掉落战利品
        if (TryGetComponent<EnemyLoot>(out EnemyLoot enemyLoot)) {
            enemyLoot.DropLootItem();
        }
        Destroy(gameObject, 0.5f); //0.5s后销毁对象
    }

    /// <summary>
    /// 重新获取玩家位置
    /// </summary>
    void ReGetPlayerPosition() {
        if (playerPosition == null) {
            playerPosition = TurnTable.playerTransform;
        }
    }

    /// <summary>
    /// 处理受伤
    /// </summary>
    /// <param name="acount">伤害值</param>
    public new void Hurt(float acount) {
        //扣血
        healthBar.GetComponent<HelthBarControler>().Decrease_Hp(acount);
        //切换状态
        Into_HurtState();
        //死亡
        if (healthBar.GetComponent<HelthBarControler>().currHP <= 0) {
            Die();
        }
        // 施加力实现击退和击飞
        if (playerPosition.position.x > transform.position.x) {
            rb.AddForce(new Vector2(-hurtForce_x, 0), ForceMode2D.Impulse);
            rb.AddForce(new Vector2(0, hurtForce_y), ForceMode2D.Impulse);
        } else {
            rb.AddForce(new Vector2(hurtForce_x, 0), ForceMode2D.Impulse);
            rb.AddForce(new Vector2(0, hurtForce_y), ForceMode2D.Impulse);
        }
    }
}
