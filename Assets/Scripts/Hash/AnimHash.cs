
using UnityEngine;


public static class AnimHash {

    //Slime
    public static readonly int hurt = Animator.StringToHash("hurt");
    public static readonly int die = Animator.StringToHash("die");

    //Player
    public static readonly int run = Animator.StringToHash("run");
    public static readonly int jump = Animator.StringToHash("jump");
    public static readonly int dodge = Animator.StringToHash("dodge");
    public static readonly int attack1 = Animator.StringToHash("attack1");
    public static readonly int dash = Animator.StringToHash("dash");
    public static readonly int attack2 = Animator.StringToHash("attack2");
    public static readonly int dashAttack = Animator.StringToHash("dashAttack");
    public static readonly int upAttack = Animator.StringToHash("upAttack");
    public static readonly int downAttack = Animator.StringToHash("downAttack");
    public static readonly int downAttack2 = Animator.StringToHash("downAttack2");
    public static readonly int sAttack = Animator.StringToHash("sAttack");

    //Trunk
    //run
    public static readonly int attack = Animator.StringToHash("attack");


    //SlimeBoss
    public static readonly int IsComBatStatu = Animator.StringToHash("IsComBatStatu");
    //attack1
    //attack2
    public static readonly int split = Animator.StringToHash("split");

    //ScareCrow
    //hurt

}
