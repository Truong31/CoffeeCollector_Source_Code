using UnityEngine;

public class SoundManager : SingletonPattern<SoundManager>
{
    [Header("Audio Sources")]
    [SerializeField] private AudioSource musicSource;
    [SerializeField] private AudioSource sfxSource;

    [Header("Audio Clips")]
    [SerializeField] private AudioClip backgroundMusic;
    [SerializeField] private AudioClip buttonClickSFX;
    [SerializeField] private AudioClip levelCompleteSFX;
    [SerializeField] private AudioClip levelFailedSFX;
    [SerializeField] private AudioClip fillBoxSFX;
    [SerializeField] private AudioClip boxMovingSFX;
    [SerializeField] private AudioClip finishBoxSFX;
    [SerializeField] private AudioClip confettiSFX;

    void Start()
    {
        PlayingSound();
        musicSource.mute = PlayerPrefs.GetInt("MusicMuted", 0) == 1;
        sfxSource.mute = PlayerPrefs.GetInt("SFXMuted", 0) == 1;
    }

    public void MuteMusic()
    {
        musicSource.mute = !musicSource.mute;
        PlayerPrefs.SetInt("MusicMuted", musicSource.mute ? 1 : 0);
    }

    public void MuteSFX()
    {
        sfxSource.mute = !sfxSource.mute;
        PlayerPrefs.SetInt("SFXMuted", sfxSource.mute ? 1 : 0);
    }


    public void PlayingSound()
    {
        musicSource.clip = backgroundMusic;
        musicSource.Play();
    }

    public void ClickButton()
    {
        sfxSource.PlayOneShot(buttonClickSFX);
    }

    public void LevelCompleteSFX()
    {
        sfxSource.PlayOneShot(levelCompleteSFX);
    }

    public void LevelFailedSFX()
    {
        sfxSource.PlayOneShot(levelFailedSFX);
    }

    public void FillBoxSFX()
    {
        sfxSource.PlayOneShot(fillBoxSFX);
    }

    public void BoxMovingSFX()
    {
        sfxSource.PlayOneShot(boxMovingSFX);
    }

    public void FinishBoxSFX()
    {
        sfxSource.PlayOneShot(finishBoxSFX);
    }

    public void ConfettiSFX()
    {
        sfxSource.PlayOneShot(confettiSFX);
    }
    
}