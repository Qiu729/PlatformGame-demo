using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Scarecrow : Enemy {

    private Animator animator;

    void Awake() {
        if (animator == null)
            animator = GetComponent<Animator>();
    }


    public void QuitHurtAnim() {
        //hit动画最后一帧调用，返回idle状态

        animator.Play("Idle");
    }

    public new void Hurt(float amount) {
        // 触发受击动画
        if (animator != null) {
            animator.SetTrigger(AnimHash.hurt);
        }
    }
}
