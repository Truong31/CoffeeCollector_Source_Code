using DG.Tweening;
using UnityEngine;

public class SettingMenu : MonoBehaviour
{
    [SerializeField] RectTransform backgroundStrip;
    [SerializeField] RectTransform image;
    [SerializeField] RectTransform[] subButtons;

    bool isExpanded = false;

    public void ToggleMenu()
    {
        if(!isExpanded)
            image.DORotate(new Vector3(0, 0, 180), 0.5f);
        else
            image.DORotate(new Vector3(0, 0, 0), 0.5f);
        isExpanded = !isExpanded;

        if (isExpanded) {
            // Kéo dài thanh nền
            backgroundStrip.DOSizeDelta(new Vector2(130, 430), 0.5f).SetEase(Ease.OutBack);
            // Đẩy các nút con xuống
            for (int i = 0; i < subButtons.Length; i++) {
                subButtons[i].DOAnchorPos(new Vector2(0, -120 * i), 0.5f).SetEase(Ease.OutBack);
            }
        } else {
            // Thu nhỏ lại
            backgroundStrip.DOSizeDelta(new Vector2(100, 100), 0.5f).SetEase(Ease.InBack);
            foreach(var btn in subButtons) {
                btn.DOAnchorPos(new Vector2(0, 18), 0.5f).SetEase(Ease.InBack);
            }
        }
    }
}
