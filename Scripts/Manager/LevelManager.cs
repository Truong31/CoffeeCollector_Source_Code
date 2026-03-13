using System.Collections;
using DG.Tweening;
using TMPro;
using UnityEngine;

public class LevelManager : MonoBehaviour
{
    [SerializeField] ParticleSystem[] confettiEffects;
    [SerializeField] TextMeshProUGUI levelText;
    [SerializeField] GameObject winPanel;
    [SerializeField] GameObject losePanel;
    [SerializeField] bool finishLevel = false;
    [Header("----------Timer----------")]
    [SerializeField] float totalTime = 60;
    [SerializeField] TextMeshProUGUI timerText;
    private float currentTimer;

    //Objects
    private Box[] boxes;
    private CoffeeCup[] coffeeCups;
    private Conveyor[] conveyors;
    private int totalBox;
    private Coroutine coundown;

    void Start()
    {
        currentTimer = totalTime;
        UpdateObjects();
        UpdateTimerAtStart();
        levelText.SetText(PlayerPrefs.GetString("LevelName"));
    }

    void OnEnable()
    {
        Observer.AddObserver("OnBoxSolved", DecreaseBox);
        Observer.AddObserver("FirstTouch", StartCoundown);
    }

    void OnDisable()
    {
        Observer.RemoveObserver("OnBoxSolved", DecreaseBox);
        Observer.RemoveObserver("FirstTouch", StartCoundown);
    }

    void UpdateObjects()
    {
        boxes = FindObjectsOfType<Box>();
        coffeeCups = FindObjectsOfType<CoffeeCup>();
        conveyors = FindObjectsOfType<Conveyor>();
        totalBox = boxes.Length;
        foreach (var box in boxes)
        {
            ObjectPooling.Instance.RegisterObj(box.gameObject, "Box");
        }
        foreach (var coffeeCup in coffeeCups)
        {
            ObjectPooling.Instance.RegisterObj(coffeeCup.gameObject, "CoffeeCup");
        }
        foreach (var conveyor in conveyors)
        {
            ObjectPooling.Instance.RegisterObj(conveyor.gameObject, "Conveyor");
        }
    }

    void StartCoundown()
    {
        if(coundown != null) return;
        coundown = StartCoroutine(UpdateTimerText());
    }

    void UpdateTimerAtStart()
    {
        int minutes = Mathf.FloorToInt(currentTimer / 60);
        int seconds = Mathf.FloorToInt(currentTimer % 60);
        timerText.text = $"{minutes}:{seconds:00}";
    }

    IEnumerator UpdateTimerText()
    {
        while(currentTimer > 0)
        {
            yield return new WaitForSeconds(1);
            currentTimer -= 1;
            int minutes = Mathf.FloorToInt(currentTimer / 60);
            int seconds = Mathf.FloorToInt(currentTimer % 60);

            if(currentTimer <= 20)
            {
                timerText.color = Color.red;
                timerText.gameObject.transform.localScale = Vector3.one;
                timerText.gameObject.transform.DOPunchScale(new Vector3(0.1f, 0.1f, 0.1f), 0.75f);
            }
            timerText.text = $"{minutes}:{seconds:00}";
        }

        if(totalBox > 0)
        {
            LevelFailed();
        }
    }

    void DecreaseBox()
    {
        totalBox--;
        if(totalBox <= 0)
        {
            LevelCompleted();
        }
    }

    void LevelCompleted()
    {
        if(finishLevel) return;
        finishLevel = true;
        if(coundown != null)
        {
            StopCoroutine(coundown);
            coundown = null;
        }
        GameManager.Instance.LevelWin();
        SoundManager.Instance.ConfettiSFX();
        UIManager.Instance.UpdateLevelIDContent();
        foreach(ParticleSystem effect in confettiEffects)
            effect.Play();
        DOVirtual.DelayedCall(1.5f, () =>
        {
            SoundManager.Instance.LevelCompleteSFX();
            winPanel.SetActive(true);
        });
    }

    void LevelFailed()
    {
        if(finishLevel) return;
        finishLevel = true;
        Debug.Log("You Lose");
        losePanel.SetActive(true);
        GameManager.Instance.LoseLife();
        DOVirtual.DelayedCall(0.5f, () =>
        {
            SoundManager.Instance.LevelFailedSFX();
        });
    }

    public void PauseGame()
    {
        Time.timeScale = 0f;
        SoundManager.Instance.ClickButton();
    }

    public void ResumeGame()
    {
        Time.timeScale = 1f;
        SoundManager.Instance.ClickButton();
    }

    public void MuteMusic()
    {
        SoundManager.Instance.MuteMusic();
    }

    public void MuteSFX()
    {
        SoundManager.Instance.MuteSFX();
    }

    public void RestartLevel()
    {
        Time.timeScale = 1f;
        GameManager.Instance.LoseLife();
        ObjectPooling.Instance.Spawn("LevelTransition");
        DOVirtual.DelayedCall(1f, () =>
        {
            LevelBuilder.Instance.UnLoadLevel();
            LevelBuilder.Instance.LoadCurrentLevel();
        });
    }

    public void HomeMenu(bool value)
    {
        Time.timeScale = 1f;
        if(value)
            GameManager.Instance.LoseLife();
        SoundManager.Instance.ClickButton();
        ObjectPooling.Instance.Spawn("LevelTransition");
        DOVirtual.DelayedCall(2, () =>
        {
            GameManager.Instance.UnLoad();
        });
    }

}
