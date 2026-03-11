using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

#region Enums

public enum Difficulty
{
    Easy,
    EasyMedium,
    Medium,
    MediumHard,
    Hard
}

#endregion

public class DifficultySelector : MonoBehaviour
{
    #region UI References

    [SerializeField] Toggle easy, easyMedium, medium, mediumHard, hard;

    [Space(10)]
    [SerializeField] Button playBtn;
    [SerializeField] Button resumBtn;

    #endregion


    #region Unity Methods

    private void Start()
    {
        CheckResumeBtnVis();
        AddListner();
    }

    #endregion


    #region Resume System

    public void CheckResumeBtnVis()
    {
        GameSaveData data = SaveManager.LoadGame();

        if (data == null)
            resumBtn.gameObject.SetActive(false);
        else
            resumBtn.gameObject.SetActive(true);
    }

    #endregion


    #region Button Listeners

    void AddListner()
    {
        playBtn.onClick.AddListener(() => { PlayGameBtn(); });
        resumBtn.onClick.AddListener(() => { ResumeGameBtn(); });
    }

    #endregion


    #region Game Start

    void PlayGameBtn()
    {
        GameManager.Instance.ResumeGame = false;
        SaveManager.ClearSave();
        GameManager.Instance.bottombar.ResetStats();

        Difficulty difficulty = GetSelectedDifficulty();

        GameManager.Instance.SetDifficulty(difficulty);
        GameManager.Instance.OpenPanel(PanelType.Game);
    }

    void ResumeGameBtn()
    {
        GameManager.Instance.ResumeGame = true;
        GameManager.Instance.OpenPanel(PanelType.Game);
    }

    #endregion


    #region Difficulty Selection

    public Difficulty GetSelectedDifficulty()
    {
        if (easy.isOn) return Difficulty.Easy;
        if (easyMedium.isOn) return Difficulty.EasyMedium;
        if (medium.isOn) return Difficulty.Medium;
        if (mediumHard.isOn) return Difficulty.MediumHard;
        if (hard.isOn) return Difficulty.Hard;

        return Difficulty.Easy;
    }

    #endregion
}