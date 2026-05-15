using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ArrowControler : MonoBehaviour {
    public float force; //子弹飞行速度
    public float destroyTime = 8f; //自动销毁的时间
    public Rigidbody2D rb;
    public Vector2 direction;

    // Start is called before the first frame update
    void Start() {
        rb = GetComponent<Rigidbody2D>();
        if (force < 0) {
            GetComponent<SpriteRenderer>().flipX = true;
        }
        rb.AddForce(direction * force);

        Destroy(gameObject, destroyTime); //自动销毁
    }

    // Update is called once per frame
    void Update() {
        Vector2 v = rb.velocity;
        float angle = Mathf.Atan2(v.y, v.x) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.AngleAxis(angle, Vector3.forward); //沿着z轴旋转
    }

    public void SetDirection(Vector2 direction) {
        this.direction = direction;
    }

    private void OnTriggerEnter2D(Collider2D collision) {
        // 与目标物体、环境或敌人碰撞
        if (!(collision.CompareTag("TargetBlock") || collision.CompareTag("Environment") || collision.CompareTag("Enemy"))) {
            return;
        }
        //Debug.Log($"与{collision.name}发生碰撞。");
        rb.simulated = false; //射中物体，取消刚体效果
        transform.parent = collision.transform; //留在射中的物体的上边

        if (collision.CompareTag("TargetBlock")) {
            collision.GetComponent<TargetBlock>().OnArrowHit();
        }
    }
}
