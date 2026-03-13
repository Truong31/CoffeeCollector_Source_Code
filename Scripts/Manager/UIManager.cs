using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;

public class UIManager : SingletonPattern<UIManager>
{
    [SerializeField] GameObject mainMenu;
    [SerializeField] GameObject cantPlayPanel;
    [SerializeField] GameObject notEnoughCashPanel;
    [SerializeField] GameObject levelIDParent;
    private List<LevelID> levelIDS = new List<LevelID>();

    void Start()
    {
        foreach(LevelID levelID in levelIDParent.GetComponentsInChildren<LevelID>())
            levelIDS.Add(levelID);
        UpdateLevelIDContent();
    }
    
    public void PlayGame()
    {
        if(PlayerPrefs.GetInt("CurrentLives") <= 0)
        {
            cantPlayPanel.SetActive(true);
            return;
        }
        Debug.Log("Play Game");
        SoundManager.Instance.ClickButton();
        ObjectPooling.Instance.Spawn("LevelTransition");
        DOVirtual.DelayedCall(1, () =>
        {
            TurnOffMainMenu();
            LevelBuilder.Instance.LoadCurrentLevel();
        });
    }
    
    public void TurnOnMainMenu() => mainMenu.SetActive(true);
    public void TurnOffMainMenu() => mainMenu.SetActive(false);
    public void TurnOnNotEnoughCash() => notEnoughCashPanel.SetActive(true);
    public void UpdateLevelIDContent()
    {
        int level = PlayerPrefs.GetInt("Level");
        foreach(LevelID levelID in levelIDS)
        {
            level++;
            levelID.UpdateContent(level);
        }
    }

}
