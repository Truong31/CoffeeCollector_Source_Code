using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Tray : MonoBehaviour
{
    public Slot[] slots;

    private void Start()
    {
        slots = GetComponentsInChildren<Slot>();
    }

    public bool IsFull()
    {
        foreach (var slot in slots)
        {
            if (!slot.isOccupied)
            {
                return false;
            }
        }
        return true;
    }

}
