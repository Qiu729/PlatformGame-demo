using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

/*
 * 处理所有背包相关的逻辑
 */

[System.Serializable]
public struct EquipmentSaveData {
    public Item weapon;
    public Item armor;
}

[System.Serializable]
public struct skillTreeSaveData {
    public int vitalityLevel;
    public int strengthLevel;
}

public class KnapSack : MonoBehaviour {
    public static KnapSack instance; // 单例实例

    public MainItem mainItem; // 引用你创建的MainItem资产
    public GameObject gridPrefab; // 格子预制体
    public GameObject bagCanvas; // 背包UI画布
    public GameObject BagPanel; // 背包UI面板
    private bool isBagOpen = false;
    [Header("PlayerInfo")]
    public TextMeshProUGUI coinAmount;
    public TextMeshProUGUI expAmount;
    public TextMeshProUGUI skillPointsAmount;
    public TextMeshProUGUI playerLvVaule;
    public TextMeshProUGUI maxHPValue;
    public TextMeshProUGUI attackValue;
    [Header("Skill Tree")]
    public TextMeshProUGUI vitalityVaule;
    public TextMeshProUGUI strengthValue;
    [Header("Equipment")]
    public GameObject weaponGrid; // 武器栏格子
    public GameObject armorGrid; // 防具栏格子
    [Header("BoxUI")]
    public GameObject boxGridPrefab;
    public GameObject boxCanvas;
    public GameObject bagPanel;
    public GameObject boxPanel;


    public int playerLevel;
    public int vitalityLevel;
    public int strengthLevel;

    private GameObject openingBox; // 当前打开的箱子

    private void Awake() {
        instance = this;
    }

    void Start() {
        // 读取装备存档数据
        LoadEquipmentSaveData();

        // 读取技能树存档数据
        LoadSkillTreeSaveData();
        // 更新角色属性显示
        var playerObject = GameObject.FindWithTag("Player");
        var playerController = PlayerFunction.GetPlayerControler(playerObject);
        playerController.SetMaxHP(playerController.GetMaxHP() + vitalityLevel * 10);
        playerController.SetBaseAttack(playerController.GetBaseAttack() + strengthLevel * 2);

        // 生成背包UI
        RefreshUI();
    }

    void Update() {
        // 按下B键打开/关闭背包UI
        if (Input.GetKeyDown(KeyCode.B)) {
            isBagOpen = !isBagOpen;
            if (isBagOpen) {
                ShowBagUI();
            } else {
                HideBagUI();
            }
        }
    }

    private void ShowBagUI() {
        bagCanvas.SetActive(true);

        // 游戏场景暂停
        Time.timeScale = 0;
    }

    private void HideBagUI() {
        bagCanvas.SetActive(false);

        // 恢复暂停
        Time.timeScale = 1;
    }

    // 刷新背包UI，在物品增减后调用
    public void RefreshUI() {
        // 清空当前所有格子
        foreach (Transform child in BagPanel.transform) {
            Destroy(child.gameObject);
        }

        // 初始化消耗品
        coinAmount.text = mainItem.coin.itemNum.ToString();
        expAmount.text = mainItem.exp.itemNum.ToString();
        skillPointsAmount.text = mainItem.skillPoints.itemNum.ToString();
        // 初始化角色属性数值
        var playerObject = GameObject.FindWithTag("Player");
        var playerController = PlayerFunction.GetPlayerControler(playerObject);
        playerLvVaule.text = playerLevel.ToString();
        maxHPValue.text = playerController.GetMaxHP().ToString();
        attackValue.text = playerController.GetBaseAttack().ToString();
        // 初始化技能点数值
        vitalityVaule.text = vitalityLevel.ToString();
        strengthValue.text = strengthLevel.ToString();

        // 遍历mainItem.itemList，为每个物品实例化gridPrefab
        foreach (Item item in mainItem.itemList) {
            GameObject newGrid = Instantiate(gridPrefab, BagPanel.transform);
            // 设置图标和数量
            var gridScript = newGrid.GetComponent<Grid>();
            gridScript.item = item;
            gridScript.gridImage.sprite = item.itemImage;
            gridScript.gridInfo.text = item.itemName.ToString() + "*" + item.itemNum.ToString();
            // 添加到背包UI
            newGrid.transform.parent = BagPanel.transform;
        }
    }

    // 打开箱子UI
    public void OpenBoxUI() {
        boxCanvas.SetActive(true);

        // 游戏场景暂停
        Time.timeScale = 0;
    }

    // 关闭箱子UI
    public void CloseBoxUI() {
        boxCanvas.SetActive(false);

        // 暂停恢复
        Time.timeScale = 1f;
    }

    // 刷新箱子UI
    public void RefreshBoxUI() {
        // 清空现有UI
        foreach (Transform child in boxPanel.transform) {
            Destroy(child.gameObject);
        }
        foreach (Transform child in bagPanel.transform) {
            Destroy(child.gameObject);
        }
        // 生成箱子物品UI
        var boxItems = openingBox.GetComponent<Box>().items;
        foreach (var boxItem in boxItems) {
            GameObject gridObj = Instantiate(boxGridPrefab, boxPanel.transform);
            Grid grid = gridObj.GetComponent<Grid>();
            grid.item = boxItem.item;
            grid.boxItemAmount = boxItem.account;
            grid.gridImage.sprite = boxItem.item.itemImage;
            grid.gridInfo.text = $"{boxItem.item.itemName}*{boxItem.account}";
        }
        // 生成背包物品UI
        foreach (Item item in mainItem.itemList) {
            GameObject gridObj = Instantiate(boxGridPrefab, bagPanel.transform);
            Grid grid = gridObj.GetComponent<Grid>();
            grid.item = item;
            grid.gridImage.sprite = item.itemImage;
            grid.gridInfo.text = $"{item.itemName}*{item.itemNum}";
        }
    }

    // 向背包添加物品
    public void AddItem(Item newItem, int amount) {
        // 判断是不是消耗品
        if (newItem.itemType == ItemType.Consumable) {
            if (newItem.itemName == mainItem.coin.itemName) {
                mainItem.coin.itemNum += amount;
                coinAmount.text = mainItem.coin.itemNum.ToString();
            } else if (newItem.itemName == mainItem.exp.itemName) {
                var exp = mainItem.exp.itemNum + amount;
                // 每15点经验值升一级
                if (exp >= 15) {
                    mainItem.skillPoints.itemNum += exp / 15;
                    mainItem.exp.itemNum = exp % 15;
                    playerLevel += exp / 15;
                    TipSpawner.Instance.SpawnTip($"等级提升{exp / 15}");
                    RefreshUI();
                } else {
                    mainItem.exp.itemNum = exp;
                }
                expAmount.text = mainItem.exp.itemNum.ToString();
            } else if (newItem.itemName == mainItem.skillPoints.itemName) {
                mainItem.skillPoints.itemNum += amount;
                skillPointsAmount.text = mainItem.skillPoints.itemNum.ToString();
            }
            return;
        }

        // 判断是叠加还是新增
        bool isAdded = false;
        if (newItem == null) {
            Debug.Log("尝试添加空物品");
            return;
        }
        if (mainItem == null) {
            Debug.Log("mainItem为空");
            return;
        }
        foreach (Item item in mainItem.itemList) {
            if (item.itemName == newItem.itemName) {
                isAdded = true;
                item.itemNum += amount; // 叠加数量
                break;
            }
        }
        if (isAdded == false) {
            mainItem.itemList.Add(newItem); // 新增物品
            mainItem.itemList[mainItem.itemList.Count - 1].itemNum = amount; // 设置数量
        }
        RefreshUI(); // 刷新显示
    }

    // 移除背包物品
    public void RemoveItem(Item removeItem, int amount) {
        foreach (Item item in mainItem.itemList) {
            if (item.itemName == removeItem.itemName) {
                item.itemNum -= amount;
                if (item.itemNum <= 0) {
                    mainItem.itemList.Remove(item);
                }
                break;
            }
        }
        RefreshUI();
    }

    public void OnVitalityAddButtonClick() {
        if (mainItem.skillPoints.itemNum < 1) {
            Debug.Log("技能点不足");
            return;
        }
        // 每次点击增加10点生命值
        var playerObject = GameObject.FindWithTag("Player");
        var playerController = PlayerFunction.GetPlayerControler(playerObject);
        vitalityLevel += 1;
        playerController.SetMaxHP(playerController.GetMaxHP() + 10);
        mainItem.skillPoints.itemNum -= 1;
        RefreshUI();
        // 弹出提示
        TipSpawner.Instance.SpawnTip("技能点 -1 \n 最大生命值 +10");

        // 保存技能树存档数据
        SaveSkillTreeSaveData();
    }

    public void OnStrengthAddButtonClick() {
        if (mainItem.skillPoints.itemNum < 1) {
            Debug.Log("技能点不足");
            return;
        }
        // 每次点击增加2点攻击力
        var playerObject = GameObject.FindWithTag("Player");
        var playerController = PlayerFunction.GetPlayerControler(playerObject);
        strengthLevel += 1;
        playerController.SetBaseAttack(playerController.GetBaseAttack() + 2);
        mainItem.skillPoints.itemNum -= 1;
        RefreshUI();
        // 弹出提示
        TipSpawner.Instance.SpawnTip("技能点 -1 \n 基础攻击力 +2");

        // 保存技能树存档数据
        SaveSkillTreeSaveData();
    }

    public void EquipWeapon(Item weapon) {
        var gridScript = weaponGrid.GetComponent<Grid>();
        // 判断是否已有装备
        if (gridScript.item != null) {
            TakeOffWeapon(gridScript.item);
        }
        // 设置图标,名字和数据
        gridScript.item = weapon;
        gridScript.gridImage.sprite = weapon.itemImage;
        gridScript.gridInfo.text = weapon.itemName.ToString();
        // 从背包中移除物品(数据层面)
        foreach (Item item in mainItem.itemList) {
            if (item.itemName == weapon.itemName) {
                item.itemNum -= 1;
                if (item.itemNum <= 0) {
                    mainItem.itemList.Remove(item);
                }
                break;
            }
        }
        // 更新角色属性
        var playerObject = GameObject.FindWithTag("Player");
        var playerController = PlayerFunction.GetPlayerControler(playerObject);
        playerController.SetBaseAttack(playerController.GetBaseAttack() + weapon.attackBonus);
        RefreshUI();

        // 保存装备存档数据
        SaveEquipmentSaveData();
    }

    public void TakeOffWeapon(Item item) {
        var gridScript = weaponGrid.GetComponent<Grid>();
        // 清空图标和名字
        gridScript.item = null;
        gridScript.gridImage.sprite = null;
        gridScript.gridInfo.text = "waepon";
        // 将物品添加回背包(数据和UI层面)
        AddItem(item, 1);
        RefreshUI();
        // 更新角色属性
        var playerObject = GameObject.FindWithTag("Player");
        var playerController = PlayerFunction.GetPlayerControler(playerObject);
        playerController.SetBaseAttack(playerController.GetBaseAttack() - item.attackBonus);
        RefreshUI();

        // 保存装备存档数据
        SaveEquipmentSaveData();
    }

    public void EquipArmor(Item armor) {
        var gridScript = armorGrid.GetComponent<Grid>();
        // 判断当前是否已有装备
        if (gridScript.item != null) {
            TakeOffArmor(gridScript.item);
        }
        // 设置图标,名字和数据
        gridScript.item = armor;
        gridScript.gridImage.sprite = armor.itemImage;
        gridScript.gridInfo.text = armor.itemName.ToString();
        // 从背包中移除物品(数据层面)
        foreach (Item item in mainItem.itemList) {
            if (item.itemName == armor.itemName) {
                item.itemNum -= 1;
                if (item.itemNum <= 0) {
                    mainItem.itemList.Remove(item);
                }
                break;
            }
        }
        // 更新角色属性
        var playerObject = GameObject.FindWithTag("Player");
        var playerController = PlayerFunction.GetPlayerControler(playerObject);
        playerController.SetMaxHP(playerController.GetMaxHP() + armor.healthBonus);
        RefreshUI();

        // 保存装备存档数据
        SaveEquipmentSaveData();
    }

    public void TakeOffArmor(Item item) {
        var gridScript = armorGrid.GetComponent<Grid>();
        // 清空图标和名字
        gridScript.gridImage.sprite = null;
        gridScript.gridInfo.text = "armor";
        gridScript.item = null;
        // 将物品添加回背包(数据和UI层面)
        AddItem(item, 1);
        // 更新角色属性
        var playerObject = GameObject.FindWithTag("Player");
        var playerController = PlayerFunction.GetPlayerControler(playerObject);
        playerController.SetMaxHP(playerController.GetMaxHP() - item.healthBonus);
        RefreshUI();

        // 保存装备存档数据
        SaveEquipmentSaveData();
    }

    public void TakeAwayBoxItem(Item boxItem, int amount) {
        // 将物品从箱子移动到背包
        KnapSack.instance.AddItem(boxItem, amount);
        // 更新箱子物品列表
        var boxItems = openingBox.GetComponent<Box>().items;
        for (int i = 0; i < boxItems.Count; i++) {
            if (boxItems[i].item == boxItem) {
                boxItems[i] = new boxItem {
                    item = boxItems[i].item,
                    account = boxItems[i].account - amount
                };
                if (boxItems[i].account <= 0) {
                    boxItems.RemoveAt(i);
                }
                break;
            }
        }
        // 保存箱子数据到本地
        openingBox.GetComponent<Box>().SaveBoxData();
    }

    public void PutBagItemToBox(Item item) {
        var boxItems = openingBox.GetComponent<Box>().items;
        boxItems.Add(new boxItem {
            item = item,
            account = item.itemNum
        });
        // 保存箱子数据到本地
        openingBox.GetComponent<Box>().SaveBoxData();
    }

    public void SetOpeningBox(GameObject box) {
        // 设置当前打开的箱子
        openingBox = box;
    }

    public void SaveEquipmentSaveData() {
        // 读取已经存在的存档数据
        var saveData = SaveManager.instance.AutoLoad();
        if (saveData == null) {
            saveData = new SaveData();
        }
        var equipmentData = saveData.equipmentSaveData;

        // 更新装备数据
        equipmentData.weapon = weaponGrid.GetComponent<Grid>().item;
        equipmentData.armor = armorGrid.GetComponent<Grid>().item;
        saveData.equipmentSaveData = equipmentData;

        // 保存存档数据
        SaveManager.instance.AutoSave(saveData);
    }

    public void LoadEquipmentSaveData() {
        // 读取存档数据
        var saveData = SaveManager.instance.AutoLoad();
        if (saveData == null) {
            return;
        }

        // 加载装备数据
        var equipmentData = saveData.equipmentSaveData;
        // 装备武器
        if (equipmentData.weapon != null) {
            EquipWeapon(equipmentData.weapon);
        }
        // 装备防具
        if (equipmentData.armor != null) {
            EquipArmor(equipmentData.armor);
        }
    }

    public void SaveSkillTreeSaveData() {
        // 读取已经存在的存档数据
        var saveData = SaveManager.instance.AutoLoad();
        if (saveData == null) {
            saveData = new SaveData();
        }
        var skillTreeData = saveData.skillTreeSaveData;
        // 更新技能树数据
        skillTreeData.vitalityLevel = vitalityLevel;
        skillTreeData.strengthLevel = strengthLevel;
        saveData.skillTreeSaveData = skillTreeData;
        // 保存存档数据
        SaveManager.instance.AutoSave(saveData);
    }

    public void LoadSkillTreeSaveData() {
        // 读取存档数据
        var saveData = SaveManager.instance.AutoLoad();
        if (saveData == null) {
            return;
        }
        // 加载技能树数据
        var skillTreeData = saveData.skillTreeSaveData;
        vitalityLevel = skillTreeData.vitalityLevel;
        strengthLevel = skillTreeData.strengthLevel;
    }
}
