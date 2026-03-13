using DG.Tweening;
using UnityEngine;
using UnityEngine.UI.Extensions;

public class PanelAnimation : MonoBehaviour
{
    [SerializeField] RectTransform panel;
    private Vector3 startPos;

    void Awake()
    {
        startPos = panel.anchoredPosition;
    }

    void OnEnable()
    {
        panel.anchoredPosition = startPos;
        Appear();
    }

    void Appear()
    {
        //panel.DOKill();
        panel.DOAnchorPosY(0, 1f).SetEase(Ease.OutBack).SetUpdate(true);;
    }

    public void Hide()
    {
        panel.DOAnchorPosY(startPos.y, 1f).SetEase(Ease.InBack).SetUpdate(true).OnComplete(() =>
        {
            gameObject.SetActive(false);
        });
    }
}
