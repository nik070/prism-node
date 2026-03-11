using System.Collections;
using UnityEngine;

public class ScreenTransition : MonoBehaviour
{
    #region References

    public CanvasGroup transitionCanvas;
    public float fadeDuration = 0.5f;

    #endregion


    #region Public Methods

    public void StartTransition(GameObject disableObj, GameObject enableObj)
    {
        StartCoroutine(TransitionRoutine(disableObj, enableObj));
    }

    #endregion


    #region Transition Routine

    IEnumerator TransitionRoutine(GameObject disableObj, GameObject enableObj)
    {
        transitionCanvas.blocksRaycasts = true;

        // Fade In
        yield return StartCoroutine(Fade(1));

        if (disableObj != null)
            disableObj.SetActive(false);

        if (enableObj != null)
            enableObj.SetActive(true);

        // Fade Out
        yield return StartCoroutine(Fade(0));
    }

    #endregion


    #region Fade System

    IEnumerator Fade(float target)
    {
        float start = transitionCanvas.alpha;
        float time = 0;

        while (time < fadeDuration)
        {
            time += Time.deltaTime;
            transitionCanvas.alpha = Mathf.Lerp(start, target, time / fadeDuration);
            yield return null;
        }

        transitionCanvas.blocksRaycasts = false;
        transitionCanvas.alpha = target;
    }

    #endregion
}