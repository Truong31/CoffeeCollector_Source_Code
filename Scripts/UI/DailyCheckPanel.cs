using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DailyCheckPanel : MonoBehaviour
{
    [SerializeField] GameObject unActivePanel;
    [SerializeField] GameObject activePanel;
    [SerializeField] GameObject checkedPanel;
    
    public void UnActivePanel()
    {
        unActivePanel.SetActive(true);
        activePanel.SetActive(false);
        checkedPanel.SetActive(false);
    }

    public void ActivePanel()
    {
        unActivePanel.SetActive(false);
        activePanel.SetActive(true);
        checkedPanel.SetActive(false);
    }

    public void CheckedPanel()
    {
        unActivePanel.SetActive(false);
        activePanel.SetActive(false);
        checkedPanel.SetActive(true);
    }
}
