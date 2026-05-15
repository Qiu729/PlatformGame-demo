using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class Popuptext : MonoBehaviour {

    public GameObject damgeTextPrefab;
    public float textExistTime;
    public float lastPopTime; //上一次弹出文本的时间

    public float addx = 0.5f;
    public float addy = 1f;

    //其他脚本调用弹出数字
    public void Popup(Vector2 position, float damge) {
        GameObject text = Instantiate(damgeTextPrefab) as GameObject;

        //向右上方向偏移
        Vector2 popupPosition = position;
        popupPosition.y += addx;
        popupPosition.x += addy;

        //短时间同时弹出的文本位置错开
        textExistTime = text.GetComponent<DamgeText>().floatTime + text.GetComponent<DamgeText>().effectTime;
        if (Time.time < lastPopTime + textExistTime) {
            addx += 0.3f;
            addy += 0.1f;
        } else {
            addx = 0.5f;
            addy = 1f;
        }
        if (addx > 2f) {
            addx = 0.5f;
            addy = 1f;
        }

        text.transform.position = popupPosition;

        //后弹出的显示在先弹出的数字前面
        text.GetComponent<TextMeshPro>().sortingOrder += 1;
        if (text.GetComponent<TextMeshPro>().sortingOrder > 1000) {
            text.GetComponent<TextMeshPro>().sortingOrder = 1;
        }

        text.GetComponent<TextMeshPro>().text = damge.ToString();

        lastPopTime = Time.time;
    }

}
