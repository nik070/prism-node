using System.Collections;
using TMPro;
using UnityEngine;

public class BottomBar : MonoBehaviour
{
    #region UI References

    [SerializeField] TextMeshProUGUI matchesTxt;
    [SerializeField] TextMeshProUGUI turnTxt;
    [SerializeField] TextMeshProUGUI timeTxt;

    #endregion


    #region Game Stats

    int matches = 0;
    int turns = 0;
    float timer = 0f;

    #endregion


    #region Timer

    Coroutine timerRoutine;

    #endregion


    #region Unity Methods

    void Start()
    {
        UpdateUI();
    }

    private void OnEnable()
    {
        // StartTimer();
    }

    #endregion


    #region UI Update

    void UpdateUI(bool IsReset = false)
    {
        matchesTxt.text = "Matches\n" + matches;
        turnTxt.text = "Turns\n" + turns;

        if (IsReset)
            timeTxt.text = "00:00";
    }

    void UpdateTimeUI()
    {
        int minutes = Mathf.FloorToInt(timer / 60);
        int seconds = Mathf.FloorToInt(timer % 60);

        timeTxt.text = $"Time  {minutes:00}:{seconds:00}";
    }

    #endregion


    #region Increase Stats

    public void IncreaseMatch()
    {
        matches++;
        matchesTxt.text = "Matches\n" + matches;
    }

    public void IncreaseTurn()
    {
        turns++;
        turnTxt.text = "Turns\n" + turns;
    }

    #endregion


    #region Timer Control

    public void StartTimer()
    {
        if (timerRoutine != null)
            StopCoroutine(timerRoutine);

        timerRoutine = StartCoroutine(TimerRoutine());
    }

    IEnumerator TimerRoutine()
    {
        while (true)
        {
            timer += Time.deltaTime;

            int minutes = Mathf.FloorToInt(timer / 60);
            int seconds = Mathf.FloorToInt(timer % 60);

            timeTxt.text = $"Time  {minutes:00}:{seconds:00}";

            yield return null;
        }
    }

    public void StopTimer()
    {
        if (timerRoutine != null)
            StopCoroutine(timerRoutine);
    }

    #endregion


    #region Get Stats

    public float GetTimer()
    {
        return timer;
    }

    public int GetTurns()
    {
        return turns;
    }

    public int GetMatches()
    {
        return matches;
    }

    #endregion


    #region Save Load

    public void SetGameStats(float savedTimer, int savedTurns, int savedMatches)
    {
        timer = savedTimer;
        turns = savedTurns;
        matches = savedMatches;

        UpdateUI();
        UpdateTimeUI();
    }

    public void ResetStats()
    {
        timer = 0;
        turns = 0;
        matches = 0;

        UpdateUI(true);
    }

    #endregion
}