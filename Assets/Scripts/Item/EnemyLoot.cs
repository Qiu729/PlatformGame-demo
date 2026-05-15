using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public struct LootItem {
    public GameObject itemPrefab;
    [Range(0f, 1f)]
    public float dropChance; // 掉落概率，0到1之间
    public int minQuantity; // 最小掉落数量
    public int maxQuantity; // 最大掉落数量
}

public class EnemyLoot : MonoBehaviour {
    public List<LootItem> loots; // 敌人掉落物品列表
    public bool isGruanteedDrop = true; // 是否保证掉落至少一件物品

    // 调用此方法以掉落物品，至少掉落一件物品
    public void DropLootItem() {
        List<LootItem> successfulDrops = new List<LootItem>();

        // 第一次遍历：收集所有成功掉落的物品
        foreach (LootItem loot in loots) {
            if (Random.value <= loot.dropChance) {
                successfulDrops.Add(loot);
            }
        }

        if (isGruanteedDrop) {
            // 如果没有物品掉落，强制掉落概率最高的物品
            if (successfulDrops.Count == 0 && loots.Count > 0) {
                LootItem highestChanceLoot = loots[0];
                foreach (LootItem loot in loots) {
                    if (loot.dropChance > highestChanceLoot.dropChance) {
                        highestChanceLoot = loot;
                    }
                }
                successfulDrops.Add(highestChanceLoot);
            }
        }

        // 生成所有成功掉落的物品
        foreach (LootItem loot in successfulDrops) {
            int quantity = Random.Range(loot.minQuantity, loot.maxQuantity + 1);
            SpawnLootItem(loot.itemPrefab, quantity);
        }
    }
    // 生成掉落物实体（视觉表现）
    private void SpawnLootItem(GameObject itemPrefab, int quantity) {
        GameObject lootObject = Instantiate(itemPrefab);
        lootObject.transform.position = transform.position + Vector3.up * 0.5f; // 在敌人上方一点的位置生成

        // 给掉落物一个随机的力，让它有抛出的效果
        Vector3 randomForce = new Vector3(
            Random.Range(-2f, 2f),
            Random.Range(2f, 4f),
            Random.Range(-2f, 2f)
        );
        lootObject.GetComponent<Rigidbody2D>().AddForce(randomForce, ForceMode2D.Impulse);
    }
}
