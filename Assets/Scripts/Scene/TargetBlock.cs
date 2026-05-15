using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TargetBlock : MonoBehaviour {

    public GameObject triggerTarget; //目标触发机关
    public void OnArrowHit() {
        Debug.Log("箭矢击中目标");
        if (triggerTarget.GetComponent<ArrowTrigger>() != null) {
            triggerTarget.GetComponent<ArrowTrigger>().OnTriggerHit();
        }
    }
}
