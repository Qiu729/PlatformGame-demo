using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PuaseMenu : MonoBehaviour {
    //暂停菜单的脚本

    public GameObject pasueMenu;

    // Update is called once per frame
    void Update() {
        if (Input.GetKeyDown(KeyCode.Escape)) {
            pasueMenu.SetActive(true);
            Time.timeScale = 0f; //游戏时间暂停
        }
    }

    public void OnBacktoGameButtonClick() {
        pasueMenu?.SetActive(false);
        Time.timeScale = 1f; //游戏时间恢复
    }

    public void OnGoToStartMenuButtonClick() {
        Time.timeScale = 1f; //游戏时间恢复
        SceneManager.LoadScene("StartMenu");
    }
}
