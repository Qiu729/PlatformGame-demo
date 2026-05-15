using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

[System.Serializable]
public struct CheckPointSaveData {
    public int Id;
    public bool isActive;
}

[System.Serializable]
public class CheckPoint : MonoBehaviour {

    [Header("检查点设置")]
    public string checkPointName; // 检查点名称
    public Transform checkPoint;

    [Header("精灵资源设置")]
    public Sprite nomarlSprite;
    public Sprite choosedSprite; // 玩家靠近时的精灵

    public bool isPlayerClosedto = false; // 玩家是否靠近检查点
    public bool isActive; // 检查点是否已激活

    private int checkPointID; // 检查点ID，用于从存档加载保存点激活状态

    private SpriteRenderer spriteRenderer;

    private void Awake() {
        // 获取组件
        spriteRenderer = GetComponent<SpriteRenderer>();

        // 生成ID
        if (string.IsNullOrEmpty(checkPointName)) {
            var pos = transform.position;
            checkPointID = Mathf.Abs((int)(pos.x * 1000 + pos.y * 1000));
        } else {
            checkPointID = Mathf.Abs(checkPointName.GetHashCode());
        }
    }
    private void Start() {
        // 读取存档数据
        if (SaveManager.instance == null) {
            Debug.LogError("无法读取存档数据: SaveManager实例不存在");
        }
        var saveData = SaveManager.instance.AutoLoad();
        if (saveData == null) {
            saveData = new SaveData();
        }
        var checkPoints = saveData.checkPoints;
        isActive = checkPoints.Find(checkPoints => checkPoints.Id == checkPointID).isActive;
    }

    private void Update() {
        if (isPlayerClosedto && Input.GetKeyDown(KeyCode.E)) {
            PlayerStartPointManger.instance.ShowCheckPointUI();
        }
    }

    private void OnTriggerEnter2D(Collider2D collision) {
        if (collision.CompareTag("Player")) {
            //PlayerStartPointManger.SetStartPoint(checkPoint.position, PlayerStartPointManger.PointType.checkPoint);
            //Debug.Log($"[CheckPoint] 触发检查点! 位置: {checkPoint.position}");

            if (isActive == false) {
                // 激活检查点
                isActive = true;

                // 生成通知
                TipSpawner.Instance.SpawnTip($"检查点 {checkPointName} 激活成功");

                // 保存检查点状态
                SaveCheckPointState();
            }

            // 更改精灵以表示已激活
            if (spriteRenderer != null && choosedSprite != null) {
                spriteRenderer.sprite = choosedSprite;
                isPlayerClosedto = true;

                // 把激活的检查点传递给管理器
                //Debug.Log($"[CheckPoint] 激活检查点: {checkPointName} at {checkPoint.position}");
                PlayerStartPointManger.instance.SetActivedCheckPoint(this);
            }
        }
    }

    private void OnTriggerExit2D(Collider2D collision) {
        if (collision.CompareTag("Player")) {
            // 更改精灵以表示未激活
            if (spriteRenderer != null && nomarlSprite != null) {
                spriteRenderer.sprite = nomarlSprite;
                isPlayerClosedto = false;
            }
        }
    }

    // 保存激活状态到存档系统
    public void SaveCheckPointState() {
        var cpData = new CheckPointSaveData {
            Id = checkPointID,
            isActive = isActive
        };
        // 先读取存档数据
        var saveData = SaveManager.instance.AutoLoad();
        if (saveData == null) {
            saveData = new SaveData();
        }
        // 更新存档
        saveData.checkPoints.RemoveAll(cp => cp.Id == checkPointID);
        saveData.checkPoints.Add(cpData);
        // 保存存档数据
        SaveManager.instance.AutoSave(saveData);
    }
}
