using System;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class DailyRewardManager : MonoBehaviour
{
    [Header("UI Elements")]
    [SerializeField] Button claimButton;
    [SerializeField] TextMeshProUGUI timerText;
    [SerializeField] DailyCheckPanel[] panels;

    private DateTime lastClaimTime;
    private int currentDay;
    private bool isReadyToClaim = false;

    void Start()
    {
        LoadData();
        CheckRewardStatus();
        UpdateUI();
    }

    void Update()
    {
        if (!isReadyToClaim)
        {
            UpdateTimerText();
        }
    }

    private void LoadData()
    {
        currentDay = PlayerPrefs.GetInt("CurrentRewardDay", 0);

        string lastClaimStr = PlayerPrefs.GetString("LastClaimTime", "");
        if (!string.IsNullOrEmpty(lastClaimStr))
        {
            lastClaimTime = DateTime.Parse(lastClaimStr);
        }
        else
        {
            lastClaimTime = DateTime.MinValue; // Chưa từng nhận quà
        }
    }

    private void CheckRewardStatus()
    {
        if (lastClaimTime == DateTime.MinValue)
        {
            isReadyToClaim = true;
            return;
        }

        TimeSpan timePassed = DateTime.Now - lastClaimTime;

        if (timePassed.TotalHours >= 48)
        {
            // Quên điểm danh (quá 48h kể từ lần cuối) -> Quay lại ngày 1
            currentDay = 0;
            isReadyToClaim = true;
        }
        else if (timePassed.TotalHours >= 24)
        {
            // Đã qua 24h nhưng chưa quá 48h -> Được nhận ngày tiếp theo
            isReadyToClaim = true;
        }
        else
        {
            // Chưa đủ 24h -> Chờ đợi
            isReadyToClaim = false;
        }
    }

    private void UpdateUI()
    {
        claimButton.interactable = isReadyToClaim;

        if (isReadyToClaim)
        {
            timerText.text = "Ready!";
        }

        for (int i = 0; i < 7; i++)
        {
            if (i < currentDay)
                panels[i].CheckedPanel();
            else if (i == currentDay)
            {
                if (isReadyToClaim)
                    panels[i].ActivePanel();
                else
                    panels[i].CheckedPanel();
            }
            else
                panels[i].UnActivePanel();
        }
    }

    private void UpdateTimerText()
    {
        if (lastClaimTime == DateTime.MinValue) return;

        TimeSpan timePassed = DateTime.Now - lastClaimTime;
        TimeSpan timeRemaining = TimeSpan.FromHours(24) - timePassed;

        if (timeRemaining.TotalSeconds <= 0)
        {
            isReadyToClaim = true;
            UpdateUI();
        }
        else
        {
            timerText.text = string.Format("Next Reward: {0:D2}:{1:D2}:{2:D2}", 
                timeRemaining.Hours, 
                timeRemaining.Minutes, 
                timeRemaining.Seconds);
        }
    }

    public void OnClaimButtonClicked()
    {
        if (!isReadyToClaim) return;

        if(currentDay == 6)
            GameManager.Instance.AddCash(150);
        else GameManager.Instance.AddCash(50);

        lastClaimTime = DateTime.Now;
        PlayerPrefs.SetString("LastClaimTime", lastClaimTime.ToString());

        isReadyToClaim = false;
        UpdateUI();

        currentDay++;

        if (currentDay >= 7)
            currentDay = 0;

        PlayerPrefs.SetInt("CurrentRewardDay", currentDay);
        PlayerPrefs.Save();
    }
}