using DG.Tweening;
using UnityEngine;

public class AddCashAni : StatUIAnim
{
    [SerializeField] RectTransform cashIcon;

    void OnEnable()
    {
        Observer.AddObserver("AddCash", PlayAnimation);
    }

    void OnDisable()
    {
        Observer.RemoveObserver("AddCash", PlayAnimation);
    }

    protected override void PlayAnimation()
    {
        base.PlayAnimation();
        Sequence addCash = DOTween.Sequence();
        float staggerDelay = 0.1f;

        for (int i = 0; i < childObjects.Length; i++)
        {
            addCash.Insert(i * staggerDelay, childObjects[i].DOAnchorPos(Vector2.zero, 0.5f).SetEase(Ease.InBack));
        }
        addCash.Append(cashIcon.DOPunchScale(Vector3.one * 0.1f, 0.25f));
        addCash.OnComplete(() => { Reset(); });
    }

    public void PlayAnim() => PlayAnimation();
}
