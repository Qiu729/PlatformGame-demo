using System.Collections;
using System.Collections.Generic;
using System.Security.Cryptography;
using TMPro;
using UnityEngine;

public class Tip : MonoBehaviour {

    public GameObject tipPanel; // 提示面板，制作弹出效果
    public TextMeshProUGUI TipContent;
    [Header("弹出效果参数")]
    public float popDuration = 0.5f; // 弹出效果持续时间
    public string popTipContent; // 提示内容

    private void Start() {
        StartCoroutine(PopEffect());
        TipContent.text = popTipContent;
    }

    public IEnumerator PopEffect() {

        float currentTime = 0f;

        // 设置初始状态
        tipPanel.transform.localScale = Vector3.zero;

        while (currentTime < popDuration) {
            // 累加时间
            currentTime += Time.deltaTime;
            // 计算这一帧的缩放比例
            float scale = Mathf.Lerp(0f, 1f, currentTime / popDuration);
            tipPanel.transform.localScale = new Vector3(scale, scale, scale);
            // 等待下一帧
            yield return null;
        }

        // 最终状态保持2s,然后销毁物体
        Destroy(gameObject, 2f);
    }
}
