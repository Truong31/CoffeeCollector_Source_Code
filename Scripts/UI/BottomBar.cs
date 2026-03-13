using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;
using UnityEngine.UI;

public class BottomBar : MonoBehaviour
{
    [SerializeField] private RectTransform panel;
    [SerializeField] private RectTransform homePanel;
    [SerializeField] private RectTransform infoPanel;
    [SerializeField] private RectTransform marketPanel;
    [SerializeField] private Button homeBtn;
    [SerializeField] private Button marketBtn;
    [SerializeField] private Button infoBtn;
    [SerializeField] private float moveDuration = 0.25f;
    private RectTransform homeRect, marketRect, infoRect;

    private RectTransform currentButton;

    void Awake()
    {
        homeRect = homeBtn.GetComponent<RectTransform>();
        marketRect = marketBtn.GetComponent<RectTransform>();
        infoRect = infoBtn.GetComponent<RectTransform>();
    }

    void Start()
    {
        ReposHomeRect(homeRect);

        homeBtn.onClick.AddListener(() => ReposHomeRect(homeRect));
        marketBtn.onClick.AddListener(() => ReposMarketRect(marketRect));
        infoBtn.onClick.AddListener(() => ReposInfoRect(infoRect));
    }

    void ReposMarketRect(RectTransform target)
    {
        if (currentButton == target) return;

        if (target == marketRect)
        {
            panel.DOAnchorPos(new Vector2(-295f, 100f), moveDuration).SetEase(Ease.OutQuad);

            target.DOAnchorPos(new Vector2(130f, 300f), moveDuration).SetEase(Ease.OutQuad);
            marketPanel.DOAnchorPosX(0, moveDuration).SetEase(Ease.OutQuad);
            target.DOScale(1.2f, 1f);

            homeRect.DOAnchorPos(new Vector2(120f, 50f), moveDuration).SetEase(Ease.OutQuad);
            homePanel.DOAnchorPosX(1300, moveDuration).SetEase(Ease.OutQuad);
            homeRect.DOScale(1f, 1f);

            infoRect.DOAnchorPos(new Vector2(-60f, 50f), moveDuration).SetEase(Ease.OutQuad);
            infoPanel.DOAnchorPosX(1300, moveDuration).SetEase(Ease.OutQuad);
            infoRect.DOScale(1f, 1f);

        }

        currentButton = target;
    }

    void ReposInfoRect(RectTransform target)
    {
        if (currentButton == target) return;

        if (target == infoRect)
        {
            panel.DOAnchorPos(new Vector2(295f, 100f), moveDuration).SetEase(Ease.OutQuad);

            target.DOAnchorPos(new Vector2(-130f, 300f), moveDuration).SetEase(Ease.OutQuad);
            infoPanel.DOAnchorPosX(0, moveDuration).SetEase(Ease.OutQuad);
            target.DOScale(1.2f, 1f);

            homeRect.DOAnchorPos(new Vector2(-130f, 50f), moveDuration).SetEase(Ease.OutQuad);
            homePanel.DOAnchorPosX(-1300, moveDuration).SetEase(Ease.OutQuad);
            homeRect.DOScale(1f, 1f);

            marketRect.DOAnchorPos(new Vector2(60f, 50f), moveDuration).SetEase(Ease.OutQuad);
            marketPanel.DOAnchorPosX(-1300, moveDuration).SetEase(Ease.OutQuad);
            marketRect.DOScale(1f, 1f);

        }

        currentButton = target;
    }

    void ReposHomeRect(RectTransform target)
    {
        if (currentButton == target) return;

        if (target == homeRect)
        {
            panel.DOAnchorPos(new Vector2(0, 100f), moveDuration).SetEase(Ease.OutQuad);

            target.DOAnchorPos(new Vector2(0, 300f), moveDuration).SetEase(Ease.OutQuad);
            homePanel.DOAnchorPosX(0, moveDuration).SetEase(Ease.OutQuad);
            target.DOScale(1.2f, 1f);

            marketRect.DOAnchorPos(new Vector2(60f, 50f), moveDuration).SetEase(Ease.OutQuad);
            marketPanel.DOAnchorPosX(-1300, moveDuration).SetEase(Ease.OutQuad);
            marketRect.DOScale(1f, 1f);

            infoRect.DOAnchorPos(new Vector2(-60f, 50f), moveDuration).SetEase(Ease.OutQuad);
            infoPanel.DOAnchorPosX(1300, moveDuration).SetEase(Ease.OutQuad);
            infoRect.DOScale(1f, 1f);
        }

        currentButton = target;
    }
}
