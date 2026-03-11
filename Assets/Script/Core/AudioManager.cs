using UnityEngine;

public class AudioManager : MonoBehaviour
{
    #region Singleton

    public static AudioManager Instance;

    #endregion


    #region References

    [Header("Audio Source")]
    public AudioSource sfxSource;

    [Header("Sound Effects")]
    public AudioClip flipSound;
    public AudioClip matchSound;
    public AudioClip mismatchSound;
    public AudioClip levelFinish;

    #endregion


    #region Unity Methods

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    #endregion


    #region Public Play Methods

    public void PlayFlip()
    {
        PlaySound(flipSound);
    }

    public void PlayMatch()
    {
        PlaySound(matchSound);
    }

    public void PlayMismatch()
    {
        PlaySound(mismatchSound);
    }

    public void PlayLevelFinish()
    {
        PlaySound(levelFinish);
    }

    #endregion


    #region Core Audio

    void PlaySound(AudioClip clip)
    {
        if (clip != null)
            sfxSource.PlayOneShot(clip);
    }

    #endregion
}