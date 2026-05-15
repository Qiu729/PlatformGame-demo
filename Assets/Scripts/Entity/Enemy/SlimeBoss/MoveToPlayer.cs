using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MoveToPlayer : StateMachineBehaviour {

    private Transform palyerPosition;
    private Transform bossPosition;
    private SpriteRenderer spriteRenderer;
    private Rigidbody2D rb;
    public float wakeDistance = 20f; //唤醒的距离
    public float attackRange = 3f; //攻击1范围
    public float attack2Range = 2f; //发动攻击2的范围
    private bool isfilp = false; //boss是否处于翻转状态
    private bool firstfilpStatue = false; //boss第一次翻转状态


    // OnStateEnter is called when a transition starts and the state machine starts to evaluate this state
    override public void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex) {
        palyerPosition = GameObject.FindGameObjectWithTag("Player").transform;
        bossPosition = animator.GetComponent<Transform>();
        spriteRenderer = animator.GetComponent<SpriteRenderer>();
        rb = animator.GetComponent<Rigidbody2D>();
        if (bossPosition.rotation.y == -180) {
            firstfilpStatue = true; //第一次翻转状态
        }
    }

    // OnStateUpdate is called on each Update frame between OnStateEnter and OnStateExit callbacks
    override public void OnStateUpdate(Animator animator, AnimatorStateInfo stateInfo, int layerIndex) {
        //判断是否在范围内
        if (palyerPosition == null) {
            // 如果玩家切换了角色形态，需要重新获取玩家位置
            palyerPosition = GameObject.FindGameObjectWithTag("Player").transform;
        }
        if (Mathf.Abs(palyerPosition.position.x - bossPosition.position.x) > wakeDistance) {
            return;
        }
        //Debug.Log("面向玩家控制模组正常");
        //面向玩家
        if (palyerPosition.position.x - bossPosition.position.x > 0 && isfilp == firstfilpStatue) {
            isfilp = true;
            bossPosition.Rotate(0, 180, 0);
        } else if (palyerPosition.position.x - bossPosition.position.x < 0 && isfilp != firstfilpStatue) {
            bossPosition.Rotate(0, 180, 0);
            isfilp = false;
        }

        //移动
        bossPosition.transform.Translate(Vector2.left * animator.GetComponent<SlimeBoss>().moveSpeed * Time.deltaTime);

        //攻击
        if (Mathf.Abs(palyerPosition.position.x - bossPosition.position.x) <= attack2Range) { //攻击2距离比较近，先判断攻击2
            animator.SetTrigger(AnimHash.attack2);
        } else if (Mathf.Abs(palyerPosition.position.x - bossPosition.position.x) <= attackRange) {
            animator.SetTrigger(AnimHash.attack1);
        }

    }

    // OnStateExit is called when a transition ends and the state machine finishes evaluating this state
    override public void OnStateExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex) {
        animator.ResetTrigger(AnimHash.attack1);
        animator.ResetTrigger(AnimHash.attack2);
        //animator.ResetTrigger(AnimHash.hurt);
    }
}
