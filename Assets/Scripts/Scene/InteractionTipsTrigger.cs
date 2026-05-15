using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class InteractionTipsTrigger : MonoBehaviour
{
    public GameObject InteractionTips; // 交互提示UI对象

    private void OnTriggerEnter2D(Collider2D other)
    {
        // 检查进入触发器的是否为玩家
        if (other.CompareTag("Player"))
        {
            //Debug.Log($"玩家进入触发器区域: {gameObject.name}");
            // 显示交互提示
            if (InteractionTips != null)
            {
                InteractionTips.SetActive(true);
                //Debug.Log($"显示交互提示: {InteractionTips.name}");
            }
            else
            {
                //Debug.LogWarning($"交互提示对象未设置，请检查 {gameObject.name} 的 InteractionTips 属性");
            }
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        // 检查离开触发器的是否为玩家
        if (other.CompareTag("Player"))
        {
            //Debug.Log($"玩家离开触发器区域: {gameObject.name}");
            // 隐藏交互提示
            if (InteractionTips != null)
            {
                InteractionTips.SetActive(false);
                //Debug.Log($"隐藏交互提示: {InteractionTips.name}");
            }
            else
            {
                //Debug.LogWarning($"交互提示对象未设置，请检查 {gameObject.name} 的 InteractionTips 属性");
            }
        }
    }
}
