using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;

public class Slot : MonoBehaviour
{
    [SerializeField] private CoffeeCup coffeeCup;
    public CoffeeCup Coffee { get => coffeeCup; set { coffeeCup = value; } }
    [SerializeField] private float duration = 0.2f;
    public bool isOccupied;

    public void FillSlot(CoffeeCup cup)
    {
        if (cup == null) return;

        isOccupied = true;
        coffeeCup = cup;
        coffeeCup.transform.SetParent(this.transform);
        Vector3 targetPos = transform.position;

        coffeeCup.transform.DOJump(targetPos, 1.5f, 1, duration).SetEase(Ease.Linear).OnComplete(() => OnSlotMoveCompleted());
    }

    void OnSlotMoveCompleted()
    {
        isOccupied = true;
        coffeeCup.transform.localPosition = Vector3.zero;
        coffeeCup.transform.localRotation = Quaternion.identity;
        SoundManager.Instance.FillBoxSFX();
    }

}
