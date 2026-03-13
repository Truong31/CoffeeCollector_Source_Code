using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Door : MonoBehaviour
{
    [SerializeField] private Conveyor conveyor;
    private Coroutine fillSlot;
    
    void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.layer == LayerMask.NameToLayer("Box"))
        {
            //Debug.Log("Box Entered Door");
            Box box = other.GetComponent<Box>();
            BoxControl boxControl = other.GetComponent<BoxControl>();
            if (boxControl != null)
            {
                if(fillSlot == null)
                    fillSlot = StartCoroutine(WaitAndFillSlots(box, boxControl));
            }
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (other.gameObject.layer == LayerMask.NameToLayer("Box"))
        {
            if(fillSlot != null)
            {
                StopCoroutine(fillSlot);
                fillSlot = null;
            }
        }
    }
    
    IEnumerator WaitAndFillSlots(Box box, BoxControl boxControl)
    {
        while (box.isDragging)
        {
            yield return null;
        }
        
        boxControl.isFillingSlots = true;
        yield return StartCoroutine(MoveCupToBox(box));
        boxControl.isFillingSlots = false;
    }

    IEnumerator MoveCupToBox(Box box)
    {
        int i = 0;
        while (i < conveyor.coffeeCupsInConveyor.Count)
        {
            if (conveyor.coffeeCupsInConveyor[i].colorType == box.colorType && !box.tray.IsFull())
            {
                for (int j = 0; j < box.tray.slots.Length; j++)
                {
                    if (!box.tray.slots[j].isOccupied)
                    {
                        Slot slot = box.tray.slots[j];
                        slot.FillSlot(conveyor.coffeeCupsInConveyor[i]);
                        conveyor.UpdateConveyor(conveyor.coffeeCupsInConveyor[i]);
                        if (box.tray.IsFull())
                        {
                            Debug.Log("Box is full");
                            box.OnComplete();
                        }
                        break;
                    }
                }
            }
            else break;
            yield return new WaitForSeconds(0.2f);
        }
    }
    
}
