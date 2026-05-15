using System.IO;
using UnityEngine;

public class SaveManager : MonoBehaviour {
    // 单例模式，方便全局访问

    public static SaveManager instance;

    private void Awake() {
        if (instance == null) {
            instance = this;
            DontDestroyOnLoad(gameObject);
        } else if (instance != this) {
            Destroy(gameObject);
        }
    }

    private string GetSavePath(string slotName) {
        return Path.Combine(Application.persistentDataPath, slotName + ".json");
    }

    // 自动存档
    public void AutoSave(SaveData data) {
        data.saveTime = System.DateTime.Now.ToString();
        SaveToFile(data, "autosave");
    }

    // 自动读档
    public SaveData AutoLoad() {
        return LoadFromFile("autosave");
    }

    // 手动存档（slotIndex从1开始）
    public void ManualSave(SaveData data, int slotIndex) {
        SaveToFile(data, $"save_slot_{slotIndex}");
    }

    // 手动读档
    public SaveData ManualLoad(int slotIndex) {
        return LoadFromFile($"save_slot_{slotIndex}");
    }

    private void SaveToFile(SaveData data, string slotName) {
        Debug.Log("1");
        string json = JsonUtility.ToJson(data, true);
        File.WriteAllText(GetSavePath(slotName), json);
    }

    private SaveData LoadFromFile(string slotName) {
        string path = GetSavePath(slotName);
        if (File.Exists(path)) {
            string json = File.ReadAllText(path);
            return JsonUtility.FromJson<SaveData>(json);
        }
        return null;
    }

    private void Start() {
        Debug.Log($"存档路径: {Application.persistentDataPath}");
    }
}
