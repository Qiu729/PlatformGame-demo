using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class TurnTable : MonoBehaviour {

    public static Transform playerTransform; //提供全局可访问的玩家位置

    [Header("输入/状态")]
    public bool isTabPress; //输入
    public bool isTabDown; //输入
    public bool isTabUp; //输入
    public bool isTurnTableOn; //轮盘打开状态
    [Header("对象")]
    public GameObject turnTable;
    public GameObject bg; //轮盘背景，设置遮罩
    public GameObject effect;
    [Header("角色的四种状态")]
    public GameObject player1Prafab;
    public GameObject player2Prafab;
    public GameObject player3Prafab;
    public GameObject player4Prafab;
    [Header("角色目前实例")]
    //public enum playerStateIndex { state1 = 1, state2 = 2, state3 = 3, state4 = 4 }; //角色目前处于哪个状态？1，2，3，4
    public int playerStateIndex;
    public GameObject prePlayer; //角色上一个状态实例
    public GameObject currPlayer; //角色当前状态实例

    public int rotateAngle; //旋转角度
    public float centerX = 417f;
    public float centerY = 375.75f;


    private void Awake() {
        currPlayer = GameObject.FindGameObjectWithTag("Player");

        if (currPlayer.GetComponent<Player1Controler>() != null) {
            //Debug.Log("Player is state1");
            playerStateIndex = 1;
        } else if (currPlayer.GetComponent<Player2Controler>() != null) {
            //Debug.Log("Player is state2");

            playerStateIndex = 2;
        } else if (false) {

        } else if (false) {

        }
        playerTransform = currPlayer.transform;
    }

    void UpdatePlayerTransform() {
        //Debug.Log("playerTranform Updated.");
        playerTransform = currPlayer.transform;
    }

    // Start is called before the first frame update
    void Start() {
    }

    // Update is called once per frame
    void Update() {
        HandleInput();
        TurnTableOn();
        RotateEffect();
        ChangePlayerState();
    }

    void HandleInput() {
        isTabPress = false;
        if (Input.GetKey(KeyCode.Tab)) {
            isTabPress = true;
        }
        if (Input.GetKeyDown(KeyCode.Tab)) {
            isTabDown = true;
        } else {
            isTabDown = false;
        }
        if (Input.GetKeyUp(KeyCode.Tab)) {
            isTabUp = true;
        } else {
            isTabUp = false;
        }
    }

    //切换状态之后设置参数
    void SetVariable() {
        currPlayer.transform.position = prePlayer.transform.position;
        UpdatePlayerTransform(); //提供给其他脚本新的玩家Transform 

        //更新血量条
        PlayerControler currPc = PlayerFunction.GetPlayerControler(currPlayer);
        PlayerControler prePc = PlayerFunction.GetPlayerControler(prePlayer);
        float currHp = prePc.GetCurrHp();
        currPc.SetCurrHp(currHp);

        //Debug.Log("参数设置成功");
    }
    void ChangePlayerState() {
        if (Input.GetKeyUp(KeyCode.Tab)) {
            if (rotateAngle == 0) {// State1

                //Debug.Log("Player state1.");
                if (playerStateIndex == 1) {
                    return;
                }
                playerStateIndex = 1;
                //生成选中状态实例
                prePlayer = currPlayer;
                Destroy(currPlayer);
                currPlayer = Instantiate(player1Prafab);
                //设置参数
                SetVariable();
            } else if (rotateAngle == 90) {// State4

                Debug.Log("Change to Player state4.");
            } else if (rotateAngle == 180) {// State3

                if (playerStateIndex == 3) {
                    return;
                }
                playerStateIndex = 3;

                //生成选中状态实例
                prePlayer = currPlayer;
                Destroy(currPlayer);
                currPlayer = Instantiate(player3Prafab);
                //设置参数
                SetVariable();
            } else if (rotateAngle == 270) {// State2

                //Debug.Log("Player state2.");
                if (playerStateIndex == 2) {
                    return;
                }
                playerStateIndex = 2;

                //生成选中状态实例
                prePlayer = currPlayer;
                Destroy(currPlayer);
                currPlayer = Instantiate(player2Prafab);
                //设置参数
                SetVariable();
            }
        }
    }

    void RotateEffect() { //旋转轮盘选择 
        if (!isTurnTableOn) {
            return;
        }
        float x = Input.mousePosition.x - centerX;
        float y = Input.mousePosition.y - centerY;

        if (Mathf.Abs(x) > Mathf.Abs(y)) {
            if (x < 0) {
                effect.transform.Rotate(0, 0, 90f - rotateAngle);
                rotateAngle = 90;
            } else if (x > 0) {
                effect.transform.Rotate(0, 0, 270f - rotateAngle);
                rotateAngle = 270;
            }
        } else if (Mathf.Abs(x) < Mathf.Abs(y)) {
            if (y > 0) {
                effect.transform.Rotate(0, 0, -rotateAngle);
                rotateAngle = 0;
            } else if (y < 0) {
                effect.transform.Rotate(0, 0, 180f - rotateAngle);
                rotateAngle = 180;
            }
        }
    }

    void TurnTableOn() {
        if (isTabDown) {
            isTurnTableOn = true;
            Time.timeScale = 0.2f; //游戏时间减速
            turnTable.SetActive(true); //打开轮盘
            bg.SetActive(true);
            effect.SetActive(true);

        } else if (isTabUp) {
            Time.timeScale = 1f; //游戏时间恢复
            turnTable.SetActive(false); //关闭轮盘
            bg.SetActive(false);
            effect.SetActive(false);
            isTurnTableOn = false;
        }
    }

}
