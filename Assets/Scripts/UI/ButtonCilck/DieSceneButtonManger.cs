using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class DieSceneButtonManger : MonoBehaviour {

    public Transform startPoint;

    public void OnClick() {
        // 读取上次死亡的关卡名称，如果没有记录则默认回到第一关
        string lastDeathLevel = PlayerPrefs.GetString("LastDeathLevel", ScenesHash.Level1);
        // 设置isFirstLoad为true以确保玩家被放置在正确的重生点
        PlayerControler.isFirstLoad = true;
        SceneManager.LoadScene(lastDeathLevel);
    }

}
