using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;

public class LevelTransition : MonoBehaviour
{
    [SerializeField] private float transitionDuration = 2.0f;
    [SerializeField] GameObject startTransition;
    [SerializeField] GameObject endTransition;
    [SerializeField] private RectTransform coffeeCup;
    [SerializeField] private RectTransform logo;

    private Coroutine transitionCoroutine;
    private Sequence animationSequence;

    void OnEnable()
    {
        transitionCoroutine = StartCoroutine(PlayTransition());
    }

    void OnDisable()
    {
        if (transitionCoroutine != null)
            StopCoroutine(transitionCoroutine);

        animationSequence?.Kill();
    }

    private IEnumerator PlayTransition()
    {
        startTransition.SetActive(true);
        CoffeeCupAppear();

        yield return new WaitForSeconds(2.5f);

        startTransition.SetActive(false);
        endTransition.SetActive(true);
        CoffeeCupDisappear();

        yield return new WaitForSeconds(1f);
        endTransition.SetActive(false);
        ObjectPooling.Instance.Despawn(this.gameObject, "LevelTransition");
    }

    private void CoffeeCupAppear()
    {
        animationSequence?.Kill();
        animationSequence = DOTween.Sequence();

        animationSequence
            .Append(
                coffeeCup.DOScale(1f, 1f).From(0f)
            )
            .Join(
                coffeeCup.DOLocalRotate(Vector3.zero, 1f, RotateMode.Fast)
                .SetEase(Ease.OutBack)
            )
            .Append(
                logo.DOScale(Vector3.one, 1f).SetEase(Ease.OutBack)
            );
    }

    private void CoffeeCupDisappear()
    {
        animationSequence?.Kill();
        animationSequence = DOTween.Sequence();

        animationSequence
            .Append(
                logo.DOScale(Vector3.zero, 0.5f).SetEase(Ease.OutBack)
            )
            .Append(
                coffeeCup.DOScale(0f, transitionDuration).SetEase(Ease.InBack)
            )
            .Join(
                coffeeCup.DOLocalRotate(new Vector3(0f, 0f, 180f), transitionDuration, RotateMode.Fast)
                .SetEase(Ease.InBack)
            );
    }
}
