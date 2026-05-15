using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SlimeBoss : MonoBehaviour {
    [Header("����")]
    public float moveSpeed = 1.5f;

    [Header("��������")]
    public float attack1Damge = 20f;
    public float attack2Damge = 30f;
    public Transform playerPosition;

    [Header("�ܵ�����")]
    public bool isHurtState;
    public float hurtForce_x;
    public float hurtForce_y;

    [Header("���׶�")]
    public bool isDie; //当前是否死亡
    public int DieCount; //��������
    public GameObject SlimeBossPrefab;

    public GameObject healthBar;
    public Animator animator;
    public Rigidbody2D rb;

    [Header("第二关通往城堡的门")]
    public GameObject doorToCastle;

    // 静态计数器，追踪场景中SlimeBoss数量
    private static int slimeBossCount = 0;

    // Start is called before the first frame update
    void Start() {
        animator = GetComponent<Animator>();
        playerPosition = TurnTable.playerTransform;
        rb = GetComponent<Rigidbody2D>();
        slimeBossCount++;
        Debug.Log($"[SlimeBoss] 生成，当前slimeBossCount: {slimeBossCount}");
    }

    // Update is called once per frame
    void Update() {
        ReGetPlayerPosition();
    }

    void JudgeAttack1() {
        if (Attack1.isPlayerInAttack1Range) {
            //Player1Controler.Instance.Hurt(attack1Damge);
            GameObject player = GameObject.FindGameObjectWithTag("Player");
            PlayerFunction.GetPlayerControler(player).Hurt(attack1Damge);
        }
    }

    void JudgeAttack2() {
        if (Attack2.isPlayerInAttack2Range) {
            //Player1Controler.Instance.Hurt(attack2Damge);
            GameObject player = GameObject.FindGameObjectWithTag("Player");
            PlayerFunction.GetPlayerControler(player).Hurt(attack1Damge);
        }
    }

    void ReGetPlayerPosition() {
        if (playerPosition == null) {
            playerPosition = TurnTable.playerTransform;
        }
    }

    public void Hurt(float amount) {
        if (healthBar.GetComponent<HelthBarControler>().currHP <= 0) {
            //Debug.LogWarning("SlimeBoss is already dead.");
            return;
        }
        //��Ѫ
        healthBar.GetComponent<HelthBarControler>().Decrease_Hp(amount);
        if (healthBar.GetComponent<HelthBarControler>().currHP <= 0) {
            Die();
        }
        // ʩ����ʵ�ֻ��˺ͻ���
        if (playerPosition.position.x > transform.position.x) {
            rb.AddForce(new Vector2(-hurtForce_x, 0), ForceMode2D.Impulse);
            rb.AddForce(new Vector2(0, hurtForce_y), ForceMode2D.Impulse);
        } else {
            rb.AddForce(new Vector2(hurtForce_x, 0), ForceMode2D.Impulse);
            rb.AddForce(new Vector2(0, hurtForce_y), ForceMode2D.Impulse);
        }
    }

    void Splite() {
        //��¡����������
        GameObject slimeBoss_Clone1 = Instantiate(SlimeBossPrefab) as GameObject;
        GameObject slimeBoss_Clone2 = Instantiate(SlimeBossPrefab) as GameObject;
        //����������

        //���ò����ٸ���
        slimeBoss_Clone1.GetComponent<SlimeBoss>().DieCount = 1;
        slimeBoss_Clone2.GetComponent<SlimeBoss>().DieCount = 1;
        slimeBoss_Clone1.GetComponent<SlimeBoss>().isDie = false;
        slimeBoss_Clone2.GetComponent<SlimeBoss>().isDie = false;
        //����λ��
        slimeBoss_Clone1.GetComponent<Transform>().position = transform.position;
        slimeBoss_Clone2.GetComponent<Transform>().position = transform.position;
        Debug.Log(transform.rotation.y);
        if (transform.rotation.y == -1) {
            slimeBoss_Clone1.GetComponent<Transform>().Rotate(0, 180, 0);
            slimeBoss_Clone2.GetComponent<Transform>().Rotate(0, 180, 0);
            Debug.Log(slimeBoss_Clone1.GetComponent<Transform>().rotation.y);
        }
        slimeBoss_Clone1.GetComponent<Transform>().Translate(new Vector2(2, 0));
        slimeBoss_Clone2.GetComponent<Transform>().Translate(new Vector2(-2, 0));
        //������ɫ��ʾ�Ƕ��׶�
        slimeBoss_Clone1.GetComponent<SpriteRenderer>().color = new Color(
            43 / 255f,
            84 / 255f,
            266 / 255f
        );
        slimeBoss_Clone2.GetComponent<SpriteRenderer>().color = Color.red;

        //��������
        slimeBoss_Clone1.GetComponent<SlimeBoss>().moveSpeed = 2.5f;
        slimeBoss_Clone2.GetComponent<SlimeBoss>().attack1Damge = 30f;
        slimeBoss_Clone2.GetComponent<SlimeBoss>().attack2Damge = 40f;

        //��Ѫ��UI����
        slimeBoss_Clone1
            .GetComponent<SlimeBoss>()
            .healthBar.GetComponent<HelthBarControler>()
            .transform.Translate(new Vector2(0, 10));
        slimeBoss_Clone2
            .GetComponent<SlimeBoss>()
            .healthBar.GetComponent<HelthBarControler>()
            .transform.Translate(new Vector2(0, -20));
        //������һ��

        Destroy(gameObject);
    }

    public void Die() {
        if (isDie) {
            return;
        }

        slimeBossCount--;
        Debug.Log($"[SlimeBoss] 死亡，当前slimeBossCount: {slimeBossCount}");
        if (DieCount == 0) {
            isDie = true;
            animator.SetBool(AnimHash.split, true);
            return;
        } else {
            // 只有最后一个SlimeBoss死亡时才隐藏门
            if (slimeBossCount == 0 && doorToCastle != null) {
                doorToCastle.SetActive(false);
                BossDoor.instance?.disuseBossDoor();
            }
            // 掉落战利品
            if (TryGetComponent<EnemyLoot>(out EnemyLoot enemyLoot)) {
                enemyLoot.DropLootItem();
            }
            // 销毁对象
            Destroy(gameObject);
        }
    }
}
