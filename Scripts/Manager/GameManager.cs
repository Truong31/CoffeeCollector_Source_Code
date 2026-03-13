using System;
using System.Collections.Generic;
using DG.Tweening;
using Sirenix.OdinInspector;
using TMPro;
using UnityEditor;
using UnityEngine;

public class GameManager : SingletonPattern<GameManager>
{
    #region "Level Manager"
    
    [TitleGroup("----------Level Manager----------")]
    [SerializeField] private string levelDirectoryPath = "Assets/LevelData";

    [TitleGroup("----------Level Manager----------")]
    [SerializeField] private List<LevelData> allLevels;
    private int currentLevelIndex;
    private bool isInitialized = false;

    protected override void Awake()
    {
        base.Awake();
        LoadTimerData();
        CheckOfflineProgress();
        LoadCashData();
        currentLevelIndex = PlayerPrefs.GetInt("Level", 0);
        isInitialized = true;
    }

    [PropertySpace(10)]
    [TitleGroup("----------Level Manager----------")]
    [Button("Update Level")]
    private void UpdateLevels()
    {
#if UNITY_EDITOR
        allLevels = new List<LevelData>();

        string[] guids = AssetDatabase.FindAssets("t:LevelData", new[] { levelDirectoryPath });

        foreach (string guid in guids)
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            LevelData level = AssetDatabase.LoadAssetAtPath<LevelData>(path);
            
            if (level != null)
            {
                allLevels.Add(level);
            }
        }
        
        Debug.Log($"Đã thêm {allLevels.Count} level vào danh sách!");
        EditorUtility.SetDirty(this); 
#endif
    }

    public LevelData GetCurrentLevelData()
    {
        if(currentLevelIndex <= allLevels.Count - 1)
        {
            return allLevels[currentLevelIndex];
        }
        return null;
    }

    public void ResetAllLevel()
    {
        currentLevelIndex = 0;
        PlayerPrefs.SetInt("Level", currentLevelIndex);
    }

    public void UnLoad()
    {
        Time.timeScale = 1;
        LevelBuilder.Instance.UnLoadLevel();
        UIManager.Instance.TurnOnMainMenu();
        DOVirtual.DelayedCall(1f, () =>
        {
            if (minusLive)
            {
                minusLive = false;
                Observer.Notify("MinusLive");
            }
            if (addCash)
            {
                addCash = false;
                Observer.Notify("AddCash");
            }
        });
    }

    void SaveProgress()
    {
        if (currentLevelIndex < allLevels.Count - 1)
        {
            currentLevelIndex++;
            PlayerPrefs.SetInt("Level", currentLevelIndex);
            PlayerPrefs.Save();
        }
        else
        {
            Debug.Log("All levels completed!");
        }
    }

    public void LevelWin()
    {
        SaveProgress();
        AddCash(50);
        UpdateCashUI();
    }

    #endregion

    #region "Life Manager" 

    [PropertySpace(15)]
    [TitleGroup("----------Life Manager----------")]
    [SerializeField] int restoreDurationInMinutes = 15;
    [SerializeField] TextMeshProUGUI livesText;
    [SerializeField] TextMeshProUGUI[] timerTexts;
    [SerializeField] int maxLives;
    private int currentLives;
    private DateTime nextLifeTime;
    private bool outOfLives = false;
    private bool minusLive = false;

     void Update()
    {
        if (currentLives < maxLives)
        {
            TimeSpan timeRemaining = nextLifeTime - DateTime.Now;

            if (timeRemaining.TotalSeconds <= 0)
            {
                RestoreLife();
            }
            else
            {
                UpdateTimerUI(timeRemaining);
            }
        }
    }

    public void LoseLife()
    {
        if (currentLives > 0)
        {
            if(!minusLive) minusLive = true;
            if (currentLives == maxLives)
            {
                nextLifeTime = DateTime.Now.AddMinutes(restoreDurationInMinutes);
            }
            
            currentLives--;
            outOfLives = (currentLives <= 0);
            SaveTimerData();
            UpdateTimerUI();
        }
        else outOfLives = true;
    }

    private void RestoreLife()
    {
        currentLives++;
        outOfLives = false;
        if (currentLives < maxLives)
        {
            nextLifeTime = nextLifeTime.AddMinutes(restoreDurationInMinutes);
        }
        SaveTimerData();
        UpdateTimerUI();
    }

    private void CheckOfflineProgress()
    {
        if (currentLives < maxLives)
        {
            if(nextLifeTime == DateTime.MinValue)
            {
                nextLifeTime = DateTime.Now.AddMinutes(restoreDurationInMinutes);
            }

            TimeSpan timePassed = DateTime.Now - nextLifeTime;

            if (timePassed.TotalSeconds >= 0)
            {
                // Tính số mạng được cộng thêm trong lúc tắt game
                int extraLives = (int)(timePassed.TotalSeconds / (restoreDurationInMinutes * 60));
                
                currentLives += (1 + extraLives); 
                
                if (currentLives >= maxLives)
                {
                    currentLives = maxLives;
                }
                else
                {
                    // Tính lại mốc thời gian cho mạng đang chạy dở
                    double remainderSeconds = timePassed.TotalSeconds % (restoreDurationInMinutes * 60);
                    nextLifeTime = DateTime.Now.AddSeconds((restoreDurationInMinutes * 60) - remainderSeconds);
                }
            }
        }

        outOfLives = (currentLives <= 0);
        SaveTimerData();
        UpdateTimerUI();
    }

    // Xử lý khi người chơi chuyển sang app khác rồi quay lại
    void OnApplicationFocus(bool hasFocus)
    {
        if (hasFocus && isInitialized)
        {
            CheckOfflineProgress();
        }
    }

    //Xử lý khi bị mất tương tác tạm thời(xem thông báo, nghe cuộc gọi...)
    void OnApplicationPause(bool isPaused)
    {
        if (!isPaused && isInitialized)
        {
            CheckOfflineProgress();
        }
    }

    private void SaveTimerData()
    {
        PlayerPrefs.SetInt("CurrentLives", currentLives);
        PlayerPrefs.SetString("NextLifeTime", nextLifeTime.Ticks.ToString());
        PlayerPrefs.Save();
    }

    private void LoadTimerData()
    {
        currentLives = PlayerPrefs.GetInt("CurrentLives", maxLives);
        
        string timeStr = PlayerPrefs.GetString("NextLifeTime", "");
        if (!string.IsNullOrEmpty(timeStr))
        {
            long ticks;
            if (long.TryParse(timeStr, out ticks))
            {
                nextLifeTime = new DateTime(ticks);
            }
        }
        else
        {
            nextLifeTime = DateTime.MinValue;
        }
        
        outOfLives = (currentLives <= 0);
    }

    private void UpdateTimerUI()
    {
        if (currentLives >= maxLives)
        {
            livesText.text = "5";
            foreach(TextMeshProUGUI timerText in timerTexts)
                if (timerText != null) timerText.text = "Max";
        }
        else
        {
            livesText.text = currentLives.ToString();
        }
    }

    private void UpdateTimerUI(TimeSpan timeRemaining)
    {
        foreach(TextMeshProUGUI timerText in timerTexts)
        {
            if (timerText != null)
            {
                timerText.text = string.Format("{0:D2}:{1:D2}", timeRemaining.Minutes, timeRemaining.Seconds);
            }
        }
    }

#endregion

    #region "Cash Manager"

    [PropertySpace(15)]
    [TitleGroup("----------Cash Manager----------")]
    [SerializeField] TextMeshProUGUI cashText;
    private int currentCash;
    private bool addCash = false;

    void LoadCashData()
    {
        currentCash = PlayerPrefs.GetInt("CurrentCash", 50);
        UpdateCashUI();
    }

    void UpdateCashUI() => cashText.SetText(currentCash.ToString());

    public void MinusCash(int value)
    {
        if(value <= currentCash)
        {
            currentCash -= value;
            UpdateCashUI();
            SaveCashData();
        }
    }

    public void AddCash(int value)
    {
        if(!addCash) addCash = true;
        currentCash += value;
        UpdateCashUI();
        SaveCashData();
    }

    public void BuyLive()
    {
        if(currentCash >= 150 && outOfLives)
        {
            outOfLives = false;
            currentLives++;
            PlayerPrefs.SetInt("CurrentLives", currentLives);
            UpdateTimerUI();

            currentCash -= 150;
            SaveCashData();
            PlayerPrefs.SetInt("CurrentCash", currentCash);
            UpdateCashUI();
        }
        else if(currentCash < 150)
            UIManager.Instance.TurnOnNotEnoughCash();
    }

    void SaveCashData()
    {
        PlayerPrefs.SetInt("CurrentCash", currentCash);
        PlayerPrefs.Save();
    }

    #endregion
}
