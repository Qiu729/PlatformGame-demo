using UnityEngine;
using UnityEngine.SceneManagement;

public class StartMenuButtonManger : MonoBehaviour {

    [SerializeField] private UnityEngine.UI.Button continueGameButton;
    [SerializeField] private GameObject confirmationDialog; // 确认对话框
    [SerializeField] private UnityEngine.UI.Button confirmButton; // 确认按钮
    [SerializeField] private UnityEngine.UI.Button cancelButton; // 取消按钮
    [SerializeField] private MainItem mainItem;

    private void Start() {
        // 检查是否有存档，没有则禁用继续游戏按钮
        string path = System.IO.Path.Combine(Application.persistentDataPath, "autosave.json");
        if (!System.IO.File.Exists(path)) {
            if (continueGameButton != null)
                continueGameButton.interactable = false;
        }

        // 确保确认对话框初始状态为隐藏
        if (confirmationDialog != null)
            confirmationDialog.SetActive(false);

        // 添加按钮事件监听
        if (confirmButton != null)
            confirmButton.onClick.AddListener(OnConfirmNewGame);
        if (cancelButton != null)
            cancelButton.onClick.AddListener(OnCancelNewGame);
    }

    public void OnStartGameButtonClick() {
        SceneManager.LoadScene("LevelChooseMenu");
    }

    public void OnQuitGameButtonClick() {
        //退出游戏
        //UnityEditor.EditorApplication.isPlaying = false;
        Application.Quit();
    }

    public void OnNewGameButtonClick() {
        // 显示确认对话框
        if (confirmationDialog != null) {
            Debug.Log("[StartMenu] 显示新游戏确认对话框");
            confirmationDialog.SetActive(true);
        } else {
            Debug.LogWarning("[StartMenu] 警告：确认对话框未设置！直接开始新游戏。");
            StartNewGame();
        }
    }

    private void OnConfirmNewGame() {
        Debug.Log("[StartMenu] 玩家确认开始新游戏");
        confirmationDialog.SetActive(false);
        StartNewGame();
    }

    private void OnCancelNewGame() {
        Debug.Log("[StartMenu] 玩家取消开始新游戏");
        confirmationDialog.SetActive(false);
    }

    private void StartNewGame() {
        // 新游戏，彻底重置所有关卡解锁状态，只解锁关卡1
        PlayerPrefs.DeleteAll(); // 清除所有旧存档和关卡解锁状态
        LevelManager.Instance.ResetAllLevels(); // 重置LevelManager中的关卡状态
        // 重置玩家物品栏
        mainItem.ResetItems();

        SaveData data = new SaveData();
        data.level = 1;
        SaveManager.instance.AutoSave(data);
        SceneManager.LoadScene("LevelChooseMenu");
    }

    public void OnContinueGameButtonClick() {
        // 继续游戏，读取存档并进入关卡选择界面
        SceneManager.LoadScene("LevelChooseMenu");
    }

    private void OnDestroy() {
        // 移除按钮事件监听
        if (confirmButton != null)
            confirmButton.onClick.RemoveListener(OnConfirmNewGame);
        if (cancelButton != null)
            cancelButton.onClick.RemoveListener(OnCancelNewGame);
    }
}
