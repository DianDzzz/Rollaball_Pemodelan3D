using System.IO;
using UnityEngine;

// Saves and loads the best (fastest) win time as JSON.
public static class HighScoreManager
{
    [System.Serializable]
    private class SaveData
    {
        public float bestTime = -1f; // -1 means no record yet
    }

    private static string FilePath => Path.Combine(Application.persistentDataPath, "highscore.json");

    // Returns the best time in seconds, or -1 if there is no record yet.
    public static float LoadBestTime()
    {
        try
        {
            if (!File.Exists(FilePath)) return -1f;
            SaveData data = JsonUtility.FromJson<SaveData>(File.ReadAllText(FilePath));
            return data != null ? data.bestTime : -1f;
        }
        catch
        {
            return -1f;
        }
    }

    // Saves the time if it is faster than the current record. Returns true if it is a new record.
    public static bool TrySaveBestTime(float time)
    {
        float best = LoadBestTime();
        if (best >= 0f && time >= best) return false;

        File.WriteAllText(FilePath, JsonUtility.ToJson(new SaveData { bestTime = time }));
        return true;
    }

    // Formats seconds as mm:ss.xx
    public static string Format(float seconds)
    {
        int minutes = (int)(seconds / 60f);
        float secs = seconds - minutes * 60f;
        return string.Format("{0:00}:{1:00.00}", minutes, secs);
    }

    public static string HighScoreLabel()
    {
        float best = LoadBestTime();
        return best < 0f ? "High Score\n--:--.--" : "High Score\n" + Format(best);
    }
}
