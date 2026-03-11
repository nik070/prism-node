using UnityEngine;
using UnityEngine.UI;
using System;
using System.Collections;

public class Card : MonoBehaviour
{
    #region Variables

    public int cardID;

    public GameObject front;
    public GameObject back;

    public bool isFlipped;
    public bool isMatched;

    public Image frontImage;

    public Action<Card> onCardSelected;

    Button btn;
    bool isAnimating;

    #endregion


    #region Unity Methods

    void Awake()
    {
        btn = GetComponent<Button>();
        btn.onClick.AddListener(OnClick);
    }

    #endregion


    #region Setup

    public void Setup(int id, Sprite sprite)
    {
        cardID = id;
        frontImage.sprite = sprite;

        isFlipped = false;
        isMatched = false;

        front.SetActive(false);
        back.SetActive(true);

        transform.rotation = Quaternion.identity;
    }

    #endregion


    #region Input

    public void OnClick()
    {
        if (isFlipped || isMatched || GridManager.isChecking || isAnimating)
            return;

        Flip(true);

        AudioManager.Instance.PlayFlip();

        onCardSelected?.Invoke(this);
    }

    #endregion


    #region Flip System

    public void Flip(bool showFront)
    {
        if (isAnimating) return;

        isFlipped = showFront;
        StartCoroutine(FlipAnimation(showFront));
    }

    IEnumerator FlipAnimation(bool showFront)
    {
        isAnimating = true;

        float duration = 0.15f;
        float time = 0f;

        Quaternion startRot = transform.rotation;
        Quaternion midRot = Quaternion.Euler(0, 90, 0);

        while (time < duration)
        {
            time += Time.deltaTime;
            transform.rotation = Quaternion.Lerp(startRot, midRot, time / duration);
            yield return null;
        }

        front.SetActive(showFront);
        back.SetActive(!showFront);

        time = 0f;

        Quaternion endRot = Quaternion.Euler(0, 180, 0);

        while (time < duration)
        {
            time += Time.deltaTime;
            transform.rotation = Quaternion.Lerp(midRot, endRot, time / duration);
            yield return null;
        }

        transform.rotation = Quaternion.identity;

        isAnimating = false;
    }

    #endregion


    #region Card State

    public void SetMatched()
    {
        isMatched = true;
        btn.interactable = false;

        if (!isFlipped)
            Flip(true);
    }

    public void FlipBack()
    {
        if (!isMatched)
            Flip(false);
    }

    #endregion
}