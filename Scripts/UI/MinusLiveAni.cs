using DG.Tweening;
using UnityEngine;
public class MinusLiveAni : StatUIAnim
{
    private CanvasGroup[] canvasGroups;
    private Sequence minusLive;

    void OnEnable()
    {
        Observer.AddObserver("MinusLive", PlayAnimation);
    }

    void OnDisable()
    {
        Observer.RemoveObserver("MinusLive", PlayAnimation);
    }

    private void CacheCanvasGroups()
    {
        if (canvasGroups == null)
        {
            canvasGroups = new CanvasGroup[childObjects.Length];
            for (int i = 0; i < childObjects.Length; i++)
            {
                canvasGroups[i] = childObjects[i].GetComponent<CanvasGroup>();
            }
        }
    }

    protected override void PlayAnimation()
    {
        base.PlayAnimation();
        CacheCanvasGroups();

        if (minusLive != null && minusLive.IsActive())
        {
            minusLive.Kill();
        }

        minusLive = DOTween.Sequence();

        for (int i = 0; i < childObjects.Length; i++)
        {
            if (canvasGroups[i] != null)
            {
                canvasGroups[i].alpha = 1f;
            }

            minusLive.Append(childObjects[i].DOAnchorPosY(-100f, 0.75f).SetRelative());
            
            if (canvasGroups[i] != null)
            {
                minusLive.Join(canvasGroups[i].DOFade(0f, 0.75f));
            }
        }

        minusLive.OnComplete(() =>
        {
            Reset();
        });
    }

    public void PlayAnim() => PlayAnimation();
}
