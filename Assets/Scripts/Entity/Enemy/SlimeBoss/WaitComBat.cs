using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WaitComBat : StateMachineBehaviour {

    private Transform palyerPosition;
    private Transform bossPosition;
    public float wakeDistance = 30f; //唤醒的距离

    // OnStateEnter is called when a transition starts and the state machine starts to evaluate this state
    override public void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex) {
        palyerPosition = GameObject.FindGameObjectWithTag("Player").transform;
        bossPosition = animator.GetComponent<Transform>();
    }

    // OnStateUpdate is called on each Update frame between OnStateEnter and OnStateExit callbacks
    override public void OnStateUpdate(Animator animator, AnimatorStateInfo stateInfo, int layerIndex) {
        if (animator.GetBool(AnimHash.IsComBatStatu) == true) {
            return;
        }
        if (palyerPosition == null) {
            // 如果玩家切换了角色形态，需要重新获取玩家位置
            palyerPosition = GameObject.FindGameObjectWithTag("Player").transform;
        }
        if (Mathf.Abs(palyerPosition.position.x - bossPosition.position.x) <= wakeDistance) {
            //Debug.Log("进入Boss战");
            animator.SetBool(AnimHash.IsComBatStatu, true);
        }
    }

    // OnStateExit is called when a transition ends and the state machine finishes evaluating this state
    override public void OnStateExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex) {

    }

}
