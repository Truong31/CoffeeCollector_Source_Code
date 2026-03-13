using DG.Tweening;
using UnityEngine;

public enum Panel
{
    Lose,
    Win
}
public class WinLosePanel : MonoBehaviour
{
    [SerializeField] Panel type;
    [SerializeField] ParticleSystem[] effects;
    [SerializeField] RectTransform[] stars;
    [SerializeField] RectTransform button;
    [SerializeField] RectTransform panel;

    void Start()
    {
        foreach(RectTransform star in stars)
            star.localScale = Vector3.zero;
        button.localScale = Vector3.zero;

        if(type == Panel.Win)
            PlayWinPanelEffect();
        else if(type == Panel.Lose)
            PlayLosePanelEffect();
    }

    void PlayWinPanelEffect()
    {
        Sequence winSequence = DOTween.Sequence();
        winSequence.Append(panel.DOAnchorPos(Vector3.zero, 1.5f).SetEase(Ease.OutBack));
        winSequence.AppendCallback(() => {
            foreach(ParticleSystem effect in effects)
                effect.Play();
        });
        foreach (var star in stars)
        {
            winSequence.Append(star.DOScale(Vector3.one, 0.5f).SetEase(Ease.InOutBack));
        }
        winSequence.Append(button.DOScale(Vector3.one, 0.8f).SetEase(Ease.OutBack));
    }

    void PlayLosePanelEffect()
    {
        Sequence loseSequence = DOTween.Sequence();
        loseSequence.Append(panel.DOAnchorPos(Vector3.zero, 1.5f).SetEase(Ease.OutBack));
        foreach (var star in stars)
        {
            loseSequence.Append(star.DOScale(Vector3.one, 0.5f).SetEase(Ease.InOutBack));
        }
        loseSequence.Append(button.DOScale(Vector3.one, 0.8f).SetEase(Ease.OutBack));
    }

}