using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ArrowTrigger : MonoBehaviour {
    public virtual void OnTriggerHit() { //当机关被弓箭击中时
        Debug.Log("弓箭触发机关");
    }
}
