using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class LevelID : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI levelIdText;

    public void UpdateContent(int value) => levelIdText.SetText(value.ToString());
}
