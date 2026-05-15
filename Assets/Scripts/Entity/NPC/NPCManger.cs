using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NPCManger : MonoBehaviour {

    [Header("Player")]
    public GameObject player;
    public Transform playerTransform;
    [Header("面向玩家")]
    public bool isFlip;
    [Header("玩家是否进入激活范围")]
    public float activeRange;
    public bool isActive;
    [Header("对话")]
    public bool isTalkStatue;
    //public GameObject talkTips;

    private void Awake() {

        //获取玩家位置
        player = GameObject.FindGameObjectWithTag("Player");
        playerTransform = PlayerFunction.GetPlayerControler(player).transform;


    }

    // Start is called before the first frame update
    void Start() {

    }

    // Update is called once per frame
    void Update() {
        ReGetPlayerTransform();
        UpdateActiveStatue();
        FaceToPlayer();
        //UpdateTalkTips();
    }

    void ReGetPlayerTransform() {
        //玩家切换形态后重新得到玩家位置

        if (playerTransform == null) {
            player = GameObject.FindGameObjectWithTag("Player");
            playerTransform = PlayerFunction.GetPlayerControler(player).transform;
        }
    }

    void FaceToPlayer() {
        //保持npc面向玩家

        if (playerTransform.position.x < transform.position.x) {
            if (isFlip == false) {
                isFlip = true;
                transform.Rotate(0, 180, 0);
            }
        } else {
            if (isFlip == true) {
                isFlip = false;
                transform.Rotate(0, -180, 0);
            }
        }
    }

    void UpdateActiveStatue() {
        //更新isActive

        if (Mathf.Abs(playerTransform.position.x - transform.position.x) < activeRange) {
            isActive = true;
        } else {
            isActive = false;
        }
    }

    //void UpdateTalkTips() {
    //    if (isActive == true) {
    //        talkTips.SetActive(true);
    //    } else {
    //        talkTips.SetActive(false);
    //    }
    //}

}
