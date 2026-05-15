using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

public class CameraFllow : MonoBehaviour {

    public Transform playerPosition;

    // Start is called before the first frame update
    void Start() {
        playerPosition = TurnTable.playerTransform;
    }
    void ReGetPlayerPosition() {
        if (playerPosition == null) {
            playerPosition = TurnTable.playerTransform;
        }
    }
    // Update is called once per frame
    void Update() {
        ReGetPlayerPosition();
        Vector3 newPosition = playerPosition.position;
        newPosition.z = -10;
        transform.position = newPosition;
    }
}
