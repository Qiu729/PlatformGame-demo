using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class BossDoor : MonoBehaviour {
    public GameObject bossDoor;
    //public int countDieBoss = 2;
    public static BossDoor instance;

    public GameObject BossPrefab; // boss预制体
    public bool isUsed = false;

    public GameObject doorToCastle; // 通往城堡的门

    private void Start() {
        instance = this;
    }

    private void OnTriggerEnter2D(Collider2D collision) {
        if (isUsed) {
            return;
        }
        if (collision.CompareTag("Player")) {
            isUsed = true;
            var Boss = Instantiate(BossPrefab) as GameObject;
            bossDoor.SetActive(true);

            // 赋值doorToCastle给新生成的SlimeBoss
            var slimeBossScript = Boss.GetComponent<SlimeBoss>();
            if (slimeBossScript != null) {
                slimeBossScript.doorToCastle = doorToCastle;
            }
        }
    }

    public void disuseBossDoor() {
        ////countDieBoss--;
        //if (countDieBoss == 0)
        //{
        //    gameObject.SetActive(false); //ͬʱȡ�����������
        //    bossDoor.SetActive(false);
        //}

        gameObject.SetActive(false); //ͬʱȡ�����������
        bossDoor.SetActive(false);
    }
}
