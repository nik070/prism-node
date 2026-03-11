using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

#region Enums

public enum PanelType
{
    Difficulty,
    Game,
    Pause,
    Settings,
    GameWin
}

#endregion

#region Serializable Classes

[System.Serializable]
public class UIPanel
{
    public PanelType type;
    public GameObject panel;
    public bool DefaultPanelSelect;
}

#endregion

public class GameManager : MonoBehaviour
{
    #region Singleton

    public static GameManager Instance;

    #endregion


    #region Panel Variables

    [Header("Panels")]
    [SerializeField] List<UIPanel> panels;

    Dictionary<PanelType, GameObject> panelDict;
    GameObject currentPanel;

    #endregion


    #region Transition

    [Header("Transition")]
    public ScreenTransition transition;

    #endregion


    #region Memory Game Logic

    List<Card> selectedCards = new List<Card>();

    public Difficulty SelectedDifficulty { get; private set; }

    #endregion


    #region References

    [Space(10), Header("Reference"), Space(10)]
    public GridManager gridManager;
    public BottomBar bottombar;
    public DifficultySelector difficultySelector;
    public WinPanel winPanel;

    #endregion


    #region Game State

    public bool ResumeGame;

    #endregion


    #region Unity Methods

    void Awake()
    {
        Instance = this;

        panelDict = new Dictionary<PanelType, GameObject>();

        foreach (var p in panels)
        {
            panelDict.Add(p.type, p.panel);

            p.panel.SetActive(false);

            if (p.DefaultPanelSelect)
            {
                currentPanel = p.panel;
                currentPanel.SetActive(true);
            }
        }
    }

    #endregion


    #region Panel System

    public void OpenPanel(PanelType panelType)
    {
        GameObject nextPanel = panelDict[panelType];

        if (currentPanel == nextPanel)
            return;

        transition.StartTransition(currentPanel, nextPanel);

        currentPanel = nextPanel;
    }

    #endregion


    #region Card System

    public void RegisterCard(Card card)
    {
        selectedCards.Add(card);

        if (selectedCards.Count == 2)
        {
            StartCoroutine(CheckMatch());
        }
    }

    IEnumerator CheckMatch()
    {
        yield return new WaitForSeconds(0.5f);

        if (selectedCards[0].cardID == selectedCards[1].cardID)
        {
            Debug.Log("Match Found");

            selectedCards[0].SetMatched();
            selectedCards[1].SetMatched();
        }
        else
        {
            selectedCards[0].FlipBack();
            selectedCards[1].FlipBack();
        }

        selectedCards.Clear();
    }

    #endregion


    #region Difficulty System

    public void SetDifficulty(Difficulty difficulty)
    {
        SelectedDifficulty = difficulty;
    }

    #endregion
}