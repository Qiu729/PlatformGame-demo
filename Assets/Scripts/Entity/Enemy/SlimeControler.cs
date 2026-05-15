using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 史莱姆控制器
/// 控制史莱姆的移动、受伤和死亡等行为
/// </summary>
public class SlimeControler : Enemy {

    [Header("游戏参数")]
    public float hurt_hp;
    [Header("移动参数")]
    public Transform playerPosition;
    public float enemyMoveSpeed;
    public float followDistance;
    [Header("受伤参数")]
    public bool isHurtState;
    public float hurtForce_x;
    public float hurtForce_y;

    //获取组件
    private Animator Anim;
    private Rigidbody2D rb;
    //public GameObject GenerateManger;
    public GameObject healthBarManger;

    void Start() {
        Anim = GetComponent<Animator>();
        rb = GetComponent<Rigidbody2D>();
        playerPosition = TurnTable.playerTransform;
    }

    // Update is called once per frame
    void Update() {
        ReGetPlayerPosition();
        Follow_Player();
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
    /// 处理史莱姆死亡
    /// </summary>
    void Die() {
        Anim.SetTrigger(AnimHash.die);
        // 掉落战利品
        if (TryGetComponent<EnemyLoot>(out EnemyLoot enemyLoot)) {
            enemyLoot.DropLootItem();
        }
        Destroy(gameObject, 0.5f); //0.5s后销毁对象
    }

    /// <summary>
    /// 跟随玩家
    /// </summary>
    void Follow_Player() {
        if (Mathf.Abs(transform.position.x - playerPosition.position.x) < followDistance) {
            transform.position = Vector2.MoveTowards(transform.position, playerPosition.position, enemyMoveSpeed * Time.deltaTime);
        }
    }

    /// <summary>
    /// 进入受伤状态
    /// </summary>
    void Into_Hurt_State() {
        isHurtState = true;
        enemyMoveSpeed = 0.6f;
    }

    /// <summary>
    /// 退出受伤状态
    /// </summary>
    void Quit_Hurt_State() {
        enemyMoveSpeed = 1.8f;
        isHurtState = false;
    }

    /// <summary>
    /// 处理史莱姆受伤
    /// </summary>
    /// <param name="acount">伤害值</param>
    public new void Hurt(float acount) {
        if (healthBarManger.GetComponent<HelthBarControler>().currHP <= 0) {
            return;
        }
        //播放动画
        Anim.SetTrigger(AnimHash.hurt);

        //扣血
        healthBarManger.GetComponent<HelthBarControler>().Decrease_Hp(acount);

        if (healthBarManger.GetComponent<HelthBarControler>().currHP <= 0) {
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
        //if (playerPosition.position.y > transform.position.y)
        //{
        //    rb.AddForce(new Vector2(0, -hurtForce_y), ForceMode2D.Impulse);
        //}
        //else
        //{
        //    rb.AddForce(new Vector2(0, hurtForce_y), ForceMode2D.Impulse);
        //}
    }
}
