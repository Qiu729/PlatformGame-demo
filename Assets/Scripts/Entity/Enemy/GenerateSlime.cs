using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using System.Threading;
using UnityEngine.UI;

/// <summary>
/// 史莱姆生成器
/// 控制史莱姆的生成和重生
/// </summary>
public class GenerateSlime : MonoBehaviour {

    public GameObject SlimePre; //史莱姆预制体
    //public List<GameObject> Slimes; //生成的史莱姆
    public GameObject Slime; //新生成的史莱姆
    public int count_Slime; //场上的史莱姆数量
    public float generateDelay = 1f; //生成史莱姆的时间间隔
    //需要手动赋值的变量
    public Transform playerPosition;
    public GameObject GenerateManger;

    // Start is called before the first frame update
    void Start() {
        StartCoroutine(Generate_Slime());
    }

    // Update is called once per frame
    void Update() {
        // 更新逻辑
    }

    /// <summary>
    /// 处理史莱姆死亡后的重生
    /// </summary>
    public void Got_Enemy() {
        Debug.Log("生成新的史莱姆");
        StartCoroutine(Generate_Slime());
    }

    /// <summary>
    /// 生成史莱姆的协程
    /// </summary>
    IEnumerator Generate_Slime() {
        yield return new WaitForSeconds(generateDelay);
        Slime = Instantiate(SlimePre) as GameObject;
        Slime.GetComponent<SlimeControler>().playerPosition = playerPosition;
        //Slime.GetComponent<SlimeControler>().GenerateManger = GenerateManger;
    }
}
