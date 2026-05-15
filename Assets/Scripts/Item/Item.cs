using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum ItemType {
    Consumable, // 消耗品
    Equipment,  // 装备
    Material    // 材料
    // 可根据需要添加更多类型
}
public enum EquipmentSubType {
    Weapon,     // 武器
    Armor,      // 护甲
    //Accessory   // 饰品
}

/*
 * 物品数据类，使用ScriptableObject创建物品数据资产
 */

[CreateAssetMenu(fileName = "New Item", menuName = "Bag/New Item")]
public class Item : ScriptableObject {
    [Header("基础信息")]
    public string itemName;      // 物品名称
    public Sprite itemImage;     // UI图标
    public int itemNum = 1;          // 持有数量
    [TextArea]
    public string itemInfo;      // 物品描述
    public ItemType itemType;    // 物品类型枚举，如消耗品、装备、材料等
    public int price;

    [Header("装备属性（仅装备类物品有效）")]
    public EquipmentSubType equipmentSubType;
    public int attackBonus; // 攻击力加成
    public int defenseBonus; // 防御力加成
    public int healthBonus; // 生命值加成

    // 辅助属性
    public bool IsEquipment => itemType == ItemType.Equipment;
    public bool IsWeapon => IsEquipment && equipmentSubType == EquipmentSubType.Weapon;
    public bool IsArmor => IsEquipment && equipmentSubType == EquipmentSubType.Armor;

}
