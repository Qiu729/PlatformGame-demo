using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class DamgeText : MonoBehaviour {

    [Header("动态效果属性")]
    public float moveUpSpeed;
    public float colorFadeSpeed; //颜色淡出速度
    public float effectTime; //效果时间
    public float floatTime; //漂浮时间
    public TextMeshPro textMesh;

    void Start() {

        textMesh = GetComponent<TextMeshPro>();

        StartCoroutine(textEffectCoroutine());

    }

    IEnumerator textEffectCoroutine() {
        float fadeTime = Time.time + effectTime;

        while (Time.time <= fadeTime) {

            //向上移动，降低透明度
            transform.Translate(new Vector3(0, moveUpSpeed, 0));
            Color newColor = textMesh.color;
            newColor.a -= colorFadeSpeed;
            textMesh.color = newColor;

            yield return new WaitForSeconds(0.2f);
        }

        yield return new WaitForSeconds(floatTime);
        Destroy(gameObject);
    }
}
