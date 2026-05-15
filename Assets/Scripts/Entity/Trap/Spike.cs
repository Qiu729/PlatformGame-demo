using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class Thorn : MonoBehaviour {



    private void OnTriggerEnter2D(Collider2D other) {
        if (other.CompareTag("Player")) {
            PlayerFunction.GetPlayerControler(other).Hurt(20f);
        }
    }
}
