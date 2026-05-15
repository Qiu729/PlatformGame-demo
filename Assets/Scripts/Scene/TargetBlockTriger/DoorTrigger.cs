using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DoorTrigger : ArrowTrigger {

    public override void OnTriggerHit() {
        Debug.Log("机关门打开");
        gameObject.SetActive(false);
    }

}
