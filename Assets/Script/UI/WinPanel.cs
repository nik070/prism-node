using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class WinPanel : MonoBehaviour
{
    #region References

    [SerializeField] TextMeshProUGUI timeTxt, turnTxt, matchesTxt;
    [SerializeField] Button homeBtn;

    #endregion


    #region Unity Methods

    private void Start()
    {
        AddListner();
    }

    #endregion


    #region Button Listeners

    void AddListner()
    {
        homeBtn.onClick.AddListener(() => MainMenu());
    }

    void MainMenu()
    {
        GameManager.Instance.OpenPanel(PanelType.Difficulty);
    }

    #endregion


    #region Set Values

    public void SetValue(float _timeTxt, int _turnTxt, int _matchesTxt)
    {
        int minutes = Mathf.FloorToInt(_timeTxt / 60);
        int seconds = Mathf.FloorToInt(_timeTxt % 60);

        timeTxt.text = "Time :- " + minutes.ToString("00") + ":" + seconds.ToString("00");
        turnTxt.text = "Turn :- " + _turnTxt.ToString();
        matchesTxt.text = "Matches :- " + _matchesTxt.ToString();
    }

    #endregion
}