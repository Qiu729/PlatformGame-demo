using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class catle : MonoBehaviour {

    [Header("精灵")]
    public Sprite catle1;
    public Sprite catle2;

    private bool isPlayerInRange = false; // 记录玩家是否在触发范围内
    private bool isTransitioning = false; // 防止重复触发场景切换

    private SpriteRenderer spriteRenderer;

    private void Awake() {
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    private void OnTriggerEnter2D(Collider2D other) {
        if (other.CompareTag("Player")) {
            isPlayerInRange = true;

            spriteRenderer.sprite = catle2;

            //Debug.Log("玩家进入城堡范围");
        }
    }

    private void OnTriggerExit2D(Collider2D other) {
        if (other.CompareTag("Player")) {
            isPlayerInRange = false;

            spriteRenderer.sprite = catle1;

            //Debug.Log("玩家离开城堡范围");
        }
    }

    private void Update() {
        // 当玩家在范围内且按下F键时，且不在切换场景过程中
        if (isPlayerInRange && Input.GetKeyDown(KeyCode.E) && !isTransitioning) {
            StartCoroutine(TransitionToChooseLevel());
        }
    }

    private IEnumerator TransitionToChooseLevel() {
        isTransitioning = true;

        // 这里可以添加场景切换前的准备工作
        // 例如：播放音效、显示提示等
        //Debug.Log("准备切换场景...");

        // 获取当前场景名称
        string currentLevel = SceneManager.GetActiveScene().name;

        // 解锁下一关
        LevelManager.Instance.CompleteCurrentLevel(currentLevel);

        // 自动存档当前关卡
        var data = SaveManager.instance.AutoLoad();
        if (data == null)
            data = new SaveData();
        data.level = currentLevel == ScenesHash.Level1 ? 2 : (currentLevel == ScenesHash.Level2 ? 3 : 1); // 例：通关1到2，2到3
        SaveManager.instance.AutoSave(data);

        // 等待一帧，确保所有准备工作完成
        yield return null;

        // 加载新场景
        SceneManager.LoadScene(ScenesHash.LevelChooseMenu);
    }
}
