using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

[System.Serializable]
public struct checkPointAndButton {
    public CheckPoint checkPoint;
    public Button button;
}

public class PlayerStartPointManger : MonoBehaviour {
    // 单例模式

    public static PlayerStartPointManger instance { get; private set; }

    private Dictionary<string, Vector3> startPoints = new Dictionary<string, Vector3>();
    private Dictionary<string, bool> hasCheckPoints = new Dictionary<string, bool>();

    [Header("传送点交互UI")]
    public GameObject checkPointCanvas;
    public GameObject checkPointListPanel;

    [Header("传送点列表，包括按钮和传送点")]
    public List<checkPointAndButton> teleportButtons; // 传送按钮列表

    [Header("复活点：每个场景都要有。传送点：仅绑定这个场景里的")]
    public GameObject startPoint; // 初始复活点
    [Header("level1")]
    public CheckPoint checkPoint1;
    public CheckPoint finalCheckPoint;
    [Header("level2")]
    public CheckPoint island1;
    public CheckPoint island2;
    public CheckPoint slimeBossIsland;


    private CheckPoint activedCheckPoint; // 当前玩家正在交互的传送点

    public enum PointType {
        startPoint,
        checkPoint
    }

    private void Awake() {
        // 实现单例模式
        if (instance == null) {
            instance = this;
            DontDestroyOnLoad(gameObject);
        } else {
            Destroy(gameObject);
        }

        // 设置初始起始点，必须在Awake中设置
        SetStartPoint(startPoint.transform.position, PointType.startPoint);
    }


    private static string GetCurrentSceneKey() {
        return SceneManager.GetActiveScene().name;
    }

    public void SetStartPoint(Vector3 point, PointType type) {
        string sceneKey = GetCurrentSceneKey();

        // 如果是起始点
        if (type == PointType.startPoint) {
            // 如果当前场景没有检查点，才设置起始点
            if (!hasCheckPoints.ContainsKey(sceneKey) || !hasCheckPoints[sceneKey]) {
                startPoints[sceneKey] = point;
                //Debug.Log($"[StartPointManger] 设置场景 {sceneKey} 的起始点: {point}");
            }
            return;
        }

        // 如果是检查点
        if (type == PointType.checkPoint) {
            hasCheckPoints[sceneKey] = true;
            startPoints[sceneKey] = point;

            // 保存检查点信息到PlayerPrefs，带上场景信息
            PlayerPrefs.SetFloat($"CheckPoint_{sceneKey}_X", point.x);
            PlayerPrefs.SetFloat($"CheckPoint_{sceneKey}_Y", point.y);
            PlayerPrefs.SetFloat($"CheckPoint_{sceneKey}_Z", point.z);
            PlayerPrefs.SetInt($"HasCheckPoint_{sceneKey}", 1);
            PlayerPrefs.Save();
            //Debug.Log($"[StartPointManger] 保存场景 {sceneKey} 的检查点: {point}");
        }
    }

    public Vector3 GetStartPoint() {
        string sceneKey = GetCurrentSceneKey();

        // 先检查是否有存档的检查点
        if (PlayerPrefs.GetInt($"HasCheckPoint_{sceneKey}", 0) == 1) {
            Vector3 savedPoint = new Vector3(
                PlayerPrefs.GetFloat($"CheckPoint_{sceneKey}_X"),
                PlayerPrefs.GetFloat($"CheckPoint_{sceneKey}_Y"),
                PlayerPrefs.GetFloat($"CheckPoint_{sceneKey}_Z")
            );
            // 确保字典中也有这个点
            startPoints[sceneKey] = savedPoint;
            hasCheckPoints[sceneKey] = true;
            //Debug.Log($"[StartPointManger] 读取场景 {sceneKey} 的检查点: {savedPoint}");
            return savedPoint;
        }

        // 如果没有存档的检查点，返回当前场景的起始点
        if (startPoints.ContainsKey(sceneKey)) {
            //Debug.Log($"[StartPointManger] 使用场景 {sceneKey} 的起始点: {startPoints[sceneKey]}");
            return startPoints[sceneKey];
        }

        // 如果连起始点都没有，返回原点（这种情况不应该发生）
        //Debug.LogWarning($"[StartPointManger] 警告：场景 {sceneKey} 没有找到起始点!");
        return Vector3.zero;
    }

    // 重置检查点（用于开始新游戏时）
    public void ResetCheckPoint() {
        //Debug.Log("[StartPointManger] 重置所有检查点");
        startPoints.Clear();
        hasCheckPoints.Clear();

        // 清除所有场景的检查点数据
        foreach (string sceneName in new[] { ScenesHash.Level1, ScenesHash.Level2, ScenesHash.Level3 }) {
            PlayerPrefs.DeleteKey($"CheckPoint_{sceneName}_X");
            PlayerPrefs.DeleteKey($"CheckPoint_{sceneName}_Y");
            PlayerPrefs.DeleteKey($"CheckPoint_{sceneName}_Z");
            PlayerPrefs.DeleteKey($"HasCheckPoint_{sceneName}");
        }
        PlayerPrefs.Save();
    }

    // 重置单个场景的检查点
    public void ResetSceneCheckPoint(string sceneName) {
        //Debug.Log($"[StartPointManger] 重置场景 {sceneName} 的检查点");
        if (startPoints.ContainsKey(sceneName)) {
            startPoints.Remove(sceneName);
        }
        if (hasCheckPoints.ContainsKey(sceneName)) {
            hasCheckPoints.Remove(sceneName);
        }

        PlayerPrefs.DeleteKey($"CheckPoint_{sceneName}_X");
        PlayerPrefs.DeleteKey($"CheckPoint_{sceneName}_Y");
        PlayerPrefs.DeleteKey($"CheckPoint_{sceneName}_Z");
        PlayerPrefs.DeleteKey($"HasCheckPoint_{sceneName}");
        PlayerPrefs.Save();
    }

    // 显示传送点交互UI
    public void ShowCheckPointUI() {
        if (checkPointCanvas != null) {
            checkPointCanvas.SetActive(true);
        }
    }

    // 隐藏传送点交互UI
    public void HideCheckPointUI() {
        // 隐藏传送点列表
        checkPointListPanel.SetActive(false);

        if (checkPointCanvas != null) {
            checkPointCanvas.SetActive(false);
        }
    }

    public void SetActivedCheckPoint(CheckPoint checkPoint) {
        activedCheckPoint = checkPoint;
    }

    public void PlayerRespawn() {
        // 重新加载场景
        // 设置isFirstLoad为true以确保玩家被放置在正确的重生点
        PlayerControler.isFirstLoad = true;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void OnRestButtonClick() {
        // 隐藏传送点列表
        checkPointListPanel.SetActive(false);
        // 设置这个传送点为复活点
        OnSetRestartPointButtonClick();
        PlayerRespawn();
    }

    public void OnTeleportButtonClick() {
        // 查询激活状态
        foreach (var checkPoint in teleportButtons) {
            if (checkPoint.checkPoint.isActive) {
                checkPoint.button.interactable = true;
            } else {
                checkPoint.button.interactable = false;
            }
        }
        // 显示传送点列表
        checkPointListPanel.SetActive(true);
    }

    public void OnSetRestartPointButtonClick() {
        // 隐藏传送点列表
        checkPointListPanel.SetActive(false);

        // 设置当前传送点为复活点
        SetStartPoint(activedCheckPoint.checkPoint.position, PointType.checkPoint);
    }

    // 关卡2的传送点按钮脚本

    public void OnIsland1ButtonClick() {
        // 将island1设置为复活点
        SetStartPoint(island1.checkPoint.position, PointType.checkPoint);
        // 传送玩家
        PlayerRespawn();
    }

    public void OnIsland2ButtonClick() {
        // 将island2设置为复活点
        SetStartPoint(island2.checkPoint.position, PointType.checkPoint);
        // 传送玩家
        PlayerRespawn();
    }

    public void OnSlimeBossIslandButtonClick() {
        // 将slimeBossIsland设置为复活点
        SetStartPoint(slimeBossIsland.checkPoint.position, PointType.checkPoint);
        // 传送玩家
        PlayerRespawn();
    }

    // 关卡1的传送点按钮脚本

    public void OnCheckPoint1ButtonClick() {
        // 将checkPoint1设置为复活点
        SetStartPoint(checkPoint1.checkPoint.position, PointType.checkPoint);
        // 传送玩家
        PlayerRespawn();
    }

    public void OnFinalCheckPointButtonClick() {
        // 将finalCheckPoint设置为复活点
        SetStartPoint(finalCheckPoint.checkPoint.position, PointType.checkPoint);
        // 传送玩家
        PlayerRespawn();
    }

}
