using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerFunction : MonoBehaviour {
    //向外部提供静态函数来管理或者访问四个角色状态

    public static PlayerControler GetPlayerControler(GameObject gameObject) { //用来得到四个状态下的脚本
        if (gameObject.GetComponent<Player1Controler>() != null) {
            return gameObject.GetComponent<Player1Controler>();
        } else if (gameObject.GetComponent<Player2Controler>() != null) {
            return gameObject.GetComponent<Player2Controler>();
        } else if (gameObject.GetComponent<Player3Controler>() != null) {
            return gameObject.GetComponent<Player3Controler>();
        } else {
            //return gameObject.GetComponent<Player4Controler>();
        }
        return null;
    }
    public static PlayerControler GetPlayerControler(Collider2D gameObject) { //用来得到四个状态下的脚本
        if (gameObject.GetComponent<Player1Controler>() != null) {
            return gameObject.GetComponent<Player1Controler>();
        } else if (gameObject.GetComponent<Player2Controler>() != null) {
            return gameObject.GetComponent<Player2Controler>();
        } else if (gameObject.GetComponent<Player3Controler>() != null) {
            return gameObject.GetComponent<Player3Controler>();
        } else {
            //return gameObject.GetComponent<Player4Controler>();
        }
        return null;
    }


}
