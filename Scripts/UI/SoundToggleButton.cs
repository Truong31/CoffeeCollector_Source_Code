using UnityEngine;
using UnityEngine.UI;

public class SoundToggleButton : MonoBehaviour
{
    public enum SoundType { Music, SFX }

    [Header("Settings")]
    [SerializeField] private SoundType soundType;

    [Header("Icons")]
    [SerializeField] private Sprite soundOnIcon;
    [SerializeField] private Sprite soundOffIcon;
    [SerializeField] private Image iconImage;

    private bool isSoundOn;

    private void Start()
    {
        // Đọc trạng thái lưu trong PlayerPrefs
        string key = soundType == SoundType.Music ? "MusicOn" : "SFXOn";
        isSoundOn = PlayerPrefs.GetInt(key, 1) == 1;
        UpdateSoundState();
    }

    public void ToggleSound()
    {
        isSoundOn = !isSoundOn;
        string key = soundType == SoundType.Music ? "MusicOn" : "SFXOn";
        PlayerPrefs.SetInt(key, isSoundOn ? 1 : 0);
        PlayerPrefs.Save();

        UpdateSoundState();
    }

    private void UpdateSoundState()
    {
        if (iconImage != null)
            iconImage.sprite = isSoundOn ? soundOnIcon : soundOffIcon;
    }
}
