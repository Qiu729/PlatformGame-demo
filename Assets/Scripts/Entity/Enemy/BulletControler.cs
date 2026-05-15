using System.Collections;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using UnityEngine;

/// <summary>
/// 子弹控制器
/// 控制子弹的移动和碰撞检测
/// </summary>
public class bulletControler : MonoBehaviour {

    public float speed; //子弹的移动速度
    public float destroyTime = 8f; //自动销毁的时间
    public Rigidbody2D rb;

    private float attackDamage; //子弹伤害

    // Start is called before the first frame update
    void Start() {
        rb = GetComponent<Rigidbody2D>();
        if (speed > 0) {
            GetComponent<SpriteRenderer>().flipX = true;
        }
        rb.velocity = transform.right * speed;
        Destroy(gameObject, destroyTime); //自动销毁
    }

    // Update is called once per frame
    void Update() {
        // 子弹的更新逻辑
    }

    /// <summary>
    /// 处理子弹碰撞
    /// </summary>
    /// <param name="collision">碰撞对象</param>
    private void OnTriggerEnter2D(Collider2D collision) {
        // 忽略敌人碰撞
        if (collision.CompareTag("Enemy")) {
            return;
        }
        // 判断碰撞
        if (collision.CompareTag("Player")) {
            PlayerFunction.GetPlayerControler(collision).Hurt(attackDamage);
        }
        Destroy(gameObject);
    }

    public void SetAttackDamage(float damage) {
        attackDamage = damage;
    }
}
