using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerStartPoint : MonoBehaviour {


    private void Start() {
        PlayerStartPointManger.instance.SetStartPoint(transform.position, PlayerStartPointManger.PointType.startPoint);

    }

}
