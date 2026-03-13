using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using System;

public class Ice : MonoBehaviour
{
    [SerializeField] private TextMeshPro icingTurnText;
    [SerializeField] private GameObject icingEffect;
    [SerializeField] private int icingTurn;
    public bool canMoving { get; private set; }

    void OnValidate()
    {
        icingTurnText.text = icingTurn.ToString();
        TurnOnVisual();
    }

    void OnEnable()
    {
        Observer.AddObserver("OnBoxSolved", DecreaseIceTurn);
    }

    void OnDisable()
    {
        Observer.RemoveObserver("OnBoxSolved", DecreaseIceTurn);
    }
    
    private void TurnOnVisual()
    {
        if (icingTurn > 0)
        {
            icingEffect.SetActive(true);
            canMoving = false;
        }
    }

    private void DecreaseIceTurn()
    {
        if (icingTurn > 0)
        {
            icingTurn--;
            icingTurnText.text = icingTurn.ToString();
            TurnOnVisual();
            if (icingTurn == 0)
            {
                canMoving = true;
                gameObject.SetActive(false);
            }
        }

    }

}
