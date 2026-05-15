using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TipSpawner : MonoBehaviour {
    // 单例模式，方便全局访问

    public static TipSpawner Instance;
    public GameObject tipPrefab; // 提示预制体

    public void Awake() {
        if (Instance == null) {
            Instance = this;
        } else {
            Destroy(gameObject); // 确保只有一个实例存在
        }
    }

    public void SpawnTip(string TipContent) {
        var tip = Instantiate(tipPrefab, transform);
        tip.GetComponentInParent<Tip>().popTipContent = TipContent;
    }

}
