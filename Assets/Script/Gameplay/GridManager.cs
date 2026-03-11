using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class GridManager : MonoBehaviour
{
    #region Inspector References

    [SerializeField] GameObject cardPrefab;
    [SerializeField] Transform gridParent;
    [SerializeField] Sprite[] cardImages;

    [SerializeField] float spacing = 10f;

    #endregion

    #region Private Variables

    GridLayoutGroup grid;
    RectTransform rect;

    int rows;
    int columns;
    int totalPairs;

    Card firstCard;
    Card secondCard;

    BottomBar bottombar;

    #endregion


    #region Public Variables

    public bool ResumeGame = false;
    public static bool isChecking = false;

    #endregion


    #region Unity Methods

    void Awake()
    {
        grid = gridParent.GetComponent<GridLayoutGroup>();
        rect = gridParent.GetComponent<RectTransform>();
        bottombar = GameManager.Instance.bottombar;
    }

    void OnEnable()
    {
        if (GameManager.Instance.ResumeGame)
        {
            GameSaveData data = SaveManager.LoadGame();

            if (data != null)
            {
                LoadSavedGame(data);
                return;
            }
        }

        SaveManager.ClearSave();
        SetDifficultyGrid();
    }

    void OnDisable()
    {
        ClearGrid();
    }

    #endregion


    #region Grid Setup

    void SetDifficultyGrid()
    {
        Difficulty difficulty = GameManager.Instance.SelectedDifficulty;

        switch (difficulty)
        {
            case Difficulty.Easy:
                rows = 4;
                columns = 2;
                break;

            case Difficulty.EasyMedium:
                rows = 3;
                columns = 4;
                break;

            case Difficulty.Medium:
                rows = 4;
                columns = 4;
                break;

            case Difficulty.MediumHard:
                rows = 6;
                columns = 5;
                break;

            case Difficulty.Hard:
                rows = 6;
                columns = 6;
                break;
        }

        SetupGrid();
        GenerateGrid();
    }

    void SetupGrid()
    {
        float width = rect.rect.width;
        float height = rect.rect.height;

        float cellWidth = (width - ((columns - 1) * spacing)) / columns;
        float cellHeight = (height - ((rows - 1) * spacing)) / rows;

        float cellSize = Mathf.Min(cellWidth, cellHeight);

        grid.cellSize = new Vector2(cellSize, cellSize);
        grid.spacing = new Vector2(spacing, spacing);
        grid.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
        grid.constraintCount = columns;
    }

    void GenerateGrid()
    {
        int totalCards = rows * columns;
        int pairCount = totalCards / 2;
        totalPairs = pairCount;

        List<int> cardIDs = new List<int>();

        for (int i = 0; i < pairCount; i++)
        {
            cardIDs.Add(i);
            cardIDs.Add(i);
        }

        for (int i = 0; i < cardIDs.Count; i++)
        {
            int rand = UnityEngine.Random.Range(i, cardIDs.Count);
            (cardIDs[i], cardIDs[rand]) = (cardIDs[rand], cardIDs[i]);
        }

        for (int i = 0; i < totalCards; i++)
        {
            GameObject cardObj = Instantiate(cardPrefab, gridParent);

            Card card = cardObj.GetComponent<Card>();

            int id = cardIDs[i];

            card.Setup(id, cardImages[id]);

            card.onCardSelected = OnCardSelected;
        }

        StartCoroutine(StartPreview());
    }

    #endregion


    #region Card Selection & Matching

    void OnCardSelected(Card card)
    {
        if (isChecking) return;

        if (firstCard == null)
        {
            firstCard = card;
            return;
        }

        if (secondCard == null)
        {
            secondCard = card;
            StartCoroutine(CheckMatch());
        }
    }

    IEnumerator CheckMatch()
    {
        isChecking = true;

        yield return new WaitForSeconds(0.6f);

        bottombar.IncreaseTurn();

        if (firstCard.cardID == secondCard.cardID)
        {
            firstCard.SetMatched();
            secondCard.SetMatched();
            AudioManager.Instance.PlayMatch();
            bottombar.IncreaseMatch();
            SaveGame();
        }
        else
        {
            firstCard.Flip(false);
            secondCard.Flip(false);
            AudioManager.Instance.PlayMismatch();
        }

        CheckWin();

        firstCard = null;
        secondCard = null;

        isChecking = false;
    }

    #endregion


    #region Win System

    void CheckWin()
    {
        if (bottombar.GetMatches() >= totalPairs)
        {
            AudioManager.Instance.PlayLevelFinish();
            GameWin();
        }
    }

    void GameWin()
    {
        isChecking = true;

        SaveManager.ClearSave();

        var GM = GameManager.Instance;

        GM.bottombar.StopTimer();

        GM.winPanel.SetValue(
            GM.bottombar.GetTimer(),
            GM.bottombar.GetTurns(),
            GM.bottombar.GetMatches()
        );

        GM.OpenPanel(PanelType.GameWin);
    }

    #endregion


    #region Preview

    IEnumerator StartPreview()
    {
        isChecking = true;

        for (int i = 0; i < gridParent.childCount; i++)
        {
            Card card = gridParent.GetChild(i).GetComponent<Card>();
            card.Flip(true);
        }

        yield return new WaitForSeconds(2f);

        for (int i = 0; i < gridParent.childCount; i++)
        {
            Card card = gridParent.GetChild(i).GetComponent<Card>();
            card.Flip(false);
        }

        bottombar.StartTimer();

        isChecking = false;
    }

    #endregion


    #region Grid Utilities

    void ClearGrid()
    {
        for (int i = gridParent.childCount - 1; i >= 0; i--)
        {
            Destroy(gridParent.GetChild(i).gameObject);
        }
    }

    #endregion


    #region Save & Load System

    public void SaveGame()
    {
        GameSaveData data = new GameSaveData();

        data.rows = rows;
        data.columns = columns;

        for (int i = 0; i < gridParent.childCount; i++)
        {
            Card card = gridParent.GetChild(i).GetComponent<Card>();

            data.cardIDs.Add(card.cardID);
            data.matchedCards.Add(card.isMatched);
            data.flippedCards.Add(card.isFlipped);
        }

        data.timer = bottombar.GetTimer();
        data.turns = bottombar.GetTurns();
        data.matches = bottombar.GetMatches();

        SaveManager.SaveGame(data);
    }

    void LoadSavedGame(GameSaveData data)
    {
        ClearGrid();

        rows = data.rows;
        columns = data.columns;

        SetupGrid();

        for (int i = 0; i < data.cardIDs.Count; i++)
        {
            GameObject cardObj = Instantiate(cardPrefab, gridParent);
            Card card = cardObj.GetComponent<Card>();

            int id = data.cardIDs[i];

            card.Setup(id, cardImages[id]);

            if (data.matchedCards[i])
            {
                card.SetMatched();
            }
            else if (data.flippedCards[i])
            {
                card.Flip(true);
            }

            card.onCardSelected = OnCardSelected;
        }

        bottombar.SetGameStats(data.timer, data.turns, data.matches);
        bottombar.StartTimer();
    }

    #endregion
}