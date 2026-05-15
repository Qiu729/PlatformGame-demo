using UnityEngine;
using System.Collections.Generic;

public class LevelManager : MonoBehaviour
{
    private static LevelManager instance;
    public static LevelManager Instance
    {
        get
        {
            if (instance == null)
            {
                instance = FindObjectOfType<LevelManager>();
                if (instance == null)
                {
                    GameObject obj = new GameObject("LevelManager");
                    instance = obj.AddComponent<LevelManager>();
                }
            }
            return instance;
        }
    }

    // 关卡解锁状态
    private Dictionary<string, bool> levelUnlockStatus = new Dictionary<string, bool>();

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
            LoadLevelStatus();
        }
        else
        {
            Destroy(gameObject);
        }
    }

    // 重置所有关卡状态为初始状态
    public void ResetAllLevels()
    {
        levelUnlockStatus.Clear();
        // 只解锁第一关
        levelUnlockStatus[ScenesHash.Level1] = true;
        levelUnlockStatus[ScenesHash.Level2] = false;
        levelUnlockStatus[ScenesHash.Level3] = false;
        SaveLevelStatus();
    }

    // 加载关卡解锁状态
    private void LoadLevelStatus()
    {
        levelUnlockStatus.Clear();
        // 默认第一关解锁
        levelUnlockStatus[ScenesHash.Level1] = true;
        levelUnlockStatus[ScenesHash.Level2] = PlayerPrefs.GetInt("Level2Unlocked", 0) == 1;
        levelUnlockStatus[ScenesHash.Level3] = PlayerPrefs.GetInt("Level3Unlocked", 0) == 1;
    }

    // 保存关卡解锁状态
    private void SaveLevelStatus()
    {
        PlayerPrefs.SetInt("Level2Unlocked", levelUnlockStatus[ScenesHash.Level2] ? 1 : 0);
        PlayerPrefs.SetInt("Level3Unlocked", levelUnlockStatus[ScenesHash.Level3] ? 1 : 0);
        PlayerPrefs.Save();
    }

    // 检查关卡是否解锁
    public bool IsLevelUnlocked(string levelName)
    {
        if (levelUnlockStatus.ContainsKey(levelName))
        {
            return levelUnlockStatus[levelName];
        }
        return false;
    }

    // 解锁关卡
    public void UnlockLevel(string levelName)
    {
        if (levelUnlockStatus.ContainsKey(levelName))
        {
            levelUnlockStatus[levelName] = true;
            SaveLevelStatus();
        }
    }

    // 通关当前关卡时调用
    public void CompleteCurrentLevel(string currentLevel)
    {
        switch (currentLevel)
        {
            case "Level1":
                UnlockLevel(ScenesHash.Level2);
                break;
            case "Level2":
                UnlockLevel(ScenesHash.Level3);
                break;
        }
    }
} 