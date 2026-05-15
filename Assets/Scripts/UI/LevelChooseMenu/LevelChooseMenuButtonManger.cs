using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class LevelChooseMenuButtonManger : MonoBehaviour {
    [SerializeField] private Button level2Button;
    [SerializeField] private Button level3Button;

    private void Start() {
        // 检查关卡解锁状态并更新UI
        UpdateLevelButtons();
    }

    private void UpdateLevelButtons() {
        // 第二关按钮状态
        level2Button.interactable = LevelManager.Instance.IsLevelUnlocked(ScenesHash.Level2);

        // 第三关按钮状态
        level3Button.interactable = LevelManager.Instance.IsLevelUnlocked(ScenesHash.Level3);
    }

    private void LoadLevel(string sceneName) {
        // 从关卡选择菜单加载时，重置该关卡的检查点
        //PlayerStartPointManger.instance.ResetSceneCheckPoint(sceneName);
        //PlayerControler.isFirstLoad = true;
        SceneManager.LoadScene(sceneName);
    }

    public void OnLevel1Click() {
        LoadLevel(ScenesHash.Level1);
    }

    public void OnLevel2Click() {
        if (LevelManager.Instance.IsLevelUnlocked(ScenesHash.Level2)) {
            LoadLevel(ScenesHash.Level2);
        }
    }

    public void OnLevel3Click() {
        if (LevelManager.Instance.IsLevelUnlocked(ScenesHash.Level3)) {
            LoadLevel(ScenesHash.Level3);
        }
    }

    public void OnGoToStartMenuButtonClick() {
        SceneManager.LoadScene(ScenesHash.StartMenu);
    }
}
