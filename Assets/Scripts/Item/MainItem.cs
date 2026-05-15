using System.Collections;
using System.Collections.Generic;
using UnityEngine;


/*
 * 主物品数据类，包含Item对象
 */
[CreateAssetMenu(fileName = "New MainItem", menuName = "Bag/New MainItem")]
public class MainItem : ScriptableObject {
    [Header("Consumable")]
    public Item coin;
    public Item exp;
    public Item skillPoints;
    [Header("Other Items")]
    public List<Item> itemList = new List<Item>();

    public void ResetItems() {
        itemList.Clear();
        coin.itemNum = 0;
        exp.itemNum = 0;
        skillPoints.itemNum = 0;
    }
}
