using System;
using System.Collections.Generic;

[Serializable]
public class SaveData {

    // 存档属性
    public string saveTime;

    // 关卡
    public int level;

    // 检查点激活状态
    public List<CheckPointSaveData> checkPoints = new List<CheckPointSaveData>();

    // 箱子状态
    public List<BoxSaveData> boxSaveDatas = new List<BoxSaveData>();

    // 角色身上的装备
    public EquipmentSaveData equipmentSaveData;

    // 角色属性加点
    public skillTreeSaveData skillTreeSaveData;
}
