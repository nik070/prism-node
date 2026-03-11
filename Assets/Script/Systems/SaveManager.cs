using System;
using System.Collections.Generic;
using UnityEngine;

#region Save Data Class

[Serializable]
public class GameSaveData
{
    public int rows;
    public int columns;

    public List<int> cardIDs = new List<int>();
    public List<bool> matchedCards = new List<bool>();
    public List<bool> flippedCards = new List<bool>();

    public float timer;
    public int turns;
    public int matches;
}

#endregion


#region Save Manager

public static class SaveManager
{
    #region Constants

    const string SAVE_KEY = "MEMORY_GAME_SAVE";

    #endregion


    #region Save

    public static void SaveGame(GameSaveData data)
    {
        string json = JsonUtility.ToJson(data);
        PlayerPrefs.SetString(SAVE_KEY, json);
        PlayerPrefs.Save();
    }

    #endregion


    #region Load

    public static GameSaveData LoadGame()
    {
        if (!PlayerPrefs.HasKey(SAVE_KEY))
            return null;

        string json = PlayerPrefs.GetString(SAVE_KEY);
        return JsonUtility.FromJson<GameSaveData>(json);
    }

    #endregion


    #region Clear

    public static void ClearSave()
    {
        PlayerPrefs.DeleteKey(SAVE_KEY);
    }

    #endregion
}

#endregion