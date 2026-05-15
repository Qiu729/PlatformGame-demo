using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/*
 * 物品栏格子类，包含物品图标和数量显示
 */

public class Grid : MonoBehaviour {
    public Item item; // 物品数据
    public Image gridImage; // 物品图标
    public TextMeshProUGUI gridInfo;    // 物品名称+数量
    public GameObject controlContainer; // 物品交互面板

    [Header("BoxItem Only")]
    public int boxItemAmount; // 物品数量（仅箱子物品使用）

    public void OnBagGridButtonClick() {
        controlContainer.SetActive(!controlContainer.activeSelf);
    }

    public void OnEquipButtonClick() {
        // 将物品装备到角色
        if (item.IsWeapon) {
            KnapSack.instance.EquipWeapon(item);
        } else if (item.IsArmor) {
            KnapSack.instance.EquipArmor(item);
        } else {
            Debug.Log("该物品无法装备");
            return;
        }
        // 将物品从背包中移除(UI层面)
        Destroy(this.gameObject);
        KnapSack.instance.RefreshUI();
        // 关闭物品交互面板
        controlContainer.SetActive(false);
        // 弹出提示
        TipSpawner.Instance.SpawnTip($"装备了{item.itemName},基础攻击力提升了{item.attackBonus},最大生命值提升了{item.healthBonus},");
    }

    public void OnTakeOffButtonClick() {
        // 弹出提示
        TipSpawner.Instance.SpawnTip($"卸下了{item.itemName},基础攻击力提升了{item.attackBonus},最大生命值提升了{item.healthBonus},");

        // 卸下角色装备
        if (item.IsWeapon) {
            KnapSack.instance.TakeOffWeapon(item);
        } else if (item.IsArmor) {
            KnapSack.instance.TakeOffArmor(item);
        }
        // 关闭物品交互面板
        controlContainer.SetActive(false);
    }

    public void OnBoxItemTakeAwayButtonClick() {
        // 将物品从箱子移动到背包
        KnapSack.instance.TakeAwayBoxItem(item, boxItemAmount);
        // 从箱子UI中移除该物品格子
        Destroy(this.gameObject);
        KnapSack.instance.RefreshBoxUI();
    }

    public void OnPutBackButtonClick() {
        // 将物品从背包放回箱子
        KnapSack.instance.PutBagItemToBox(item);
        // 从背包物品中移除这个物品数据
        KnapSack.instance.RemoveItem(item, item.itemNum);
        // 从背包UI中移除该物品格子
        Destroy(this.gameObject);
        KnapSack.instance.RefreshBoxUI();
    }
}
