using UnityEngine;
using UnityEngine.UI;

public class GamePanel : MonoBehaviour
{
    #region References

    [SerializeField] Button mainMenuBtn;
    [SerializeField] GameManager gameManager;

    #endregion

    #region Unity Methods

    void Start()
    {
        AddListner();
        gameManager = GameManager.Instance;
    }

    void Update()
    {

    }

    #endregion

    #region Button Listeners

    void AddListner()
    {
        mainMenuBtn.onClick.AddListener(() =>
        {
            gameManager.OpenPanel(PanelType.Difficulty);
            gameManager.bottombar.StopTimer();
            gameManager.gridManager.SaveGame();
            gameManager.difficultySelector.CheckResumeBtnVis();
        });
    }

    #endregion
}