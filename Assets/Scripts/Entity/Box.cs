using System.Collections;
using System.Collections.Generic;
using System.Net.NetworkInformation;
using UnityEngine;
using System.IO;
using Unity.VisualScripting;

[System.Serializable]
public struct boxItem {
    public Item item;
    public int account;
}

// 箱子数据保存类
[System.Serializable]
public class BoxSaveData {
    public string boxId;
    public bool isOpen;
    public List<boxItem> items = new List<boxItem>();
}

public class Box : MonoBehaviour {

    public bool isOpen = false;
    public bool isPlayerNear = false;

    [Header("打开/关闭图片")]
    public Sprite closeSprite;
    public Sprite choosedSprite; // 被选中时的图片
    public Sprite openSprite;

    [Header("物品列表")]
    public List<boxItem> items = new List<boxItem>();

    [Header("箱子ID")]
    public string boxId; // 每个箱子的唯一标识符

    private SpriteRenderer spriteRenderer;

    private void Awake() {
        spriteRenderer = GetComponent<SpriteRenderer>();

        // 生成ID
        if (string.IsNullOrEmpty(boxId)) {
            // 根据位置生成唯一ID
            var pos = transform.position;
            boxId = "Box_" + pos.x.ToString("F2") + "_" + pos.y.ToString("F2");
        }

    }

    private void Start() {
        // 加载保存的数据
        LoadBoxData();
    }

    private void Update() {

        if (isPlayerNear && Input.GetKeyDown(KeyCode.E)) {
            isOpen = !isOpen;

            if (isOpen) {
                spriteRenderer.sprite = openSprite;

                KnapSack.instance.OpenBoxUI();
                KnapSack.instance.RefreshBoxUI();
            } else {
                KnapSack.instance.CloseBoxUI();
            }

        }
    }

    private void OnTriggerEnter2D(Collider2D collision) {
        if (collision.gameObject.CompareTag("Player")) {
            isPlayerNear = true;
            if (!isOpen) {
                spriteRenderer.sprite = choosedSprite;
            }

            // 把箱子列表传给背包管理器
            KnapSack.instance.SetOpeningBox(this.gameObject);
        }
    }

    private void OnTriggerExit2D(Collider2D collision) {
        if (collision.gameObject.CompareTag("Player")) {
            isPlayerNear = false;
            if (!isOpen) {
                spriteRenderer.sprite = closeSprite;
            }
        }
    }

    // 保存箱子数据到JSON文件
    public void SaveBoxData() {

        // 获取之前的保存数据
        var saveData = SaveManager.instance.AutoLoad();
        if (saveData == null) {
            saveData = new SaveData();
        }
        var boxSaveData = saveData.boxSaveDatas;

        // 查找当前箱子的保存数据
        BoxSaveData currentBoxData = boxSaveData.Find(b => b.boxId == boxId);
        if (currentBoxData != null) {
            // 更新已有数据
            currentBoxData.isOpen = isOpen;
            currentBoxData.items = new List<boxItem>(items);
        } else {
            // 创建新的保存数据
            currentBoxData = new BoxSaveData();
            currentBoxData.boxId = boxId;
            currentBoxData.isOpen = isOpen;
            currentBoxData.items = new List<boxItem>(items);
            boxSaveData.Add(currentBoxData);
        }

        // 保存回存档数据
        saveData.boxSaveDatas = boxSaveData;
        SaveManager.instance.AutoSave(saveData);
    }

    // 从JSON文件加载箱子数据
    private void LoadBoxData() {
        // 获取之前的保存数据
        var saveData = SaveManager.instance.AutoLoad();
        if (saveData == null) {
            saveData = new SaveData();
        }
        var boxSaveData = saveData.boxSaveDatas;

        // 查找当前箱子的保存数据
        BoxSaveData currentBoxData = boxSaveData.Find(b => b.boxId == boxId);
        if (currentBoxData != null) {
            // 加载数据
            isOpen = currentBoxData.isOpen;
            items = new List<boxItem>(currentBoxData.items);
            // 更新箱子图片状态
            if (isOpen) {
                spriteRenderer.sprite = openSprite;
            } else {
                spriteRenderer.sprite = closeSprite;
            }
        }
    }

    // 当物品列表发生变化时调用（在背包系统中调用）
    public void OnItemsChanged() {
        SaveBoxData();
    }

    // 当游戏对象被销毁时保存数据
    private void OnDestroy() {
        SaveBoxData();
    }
}
