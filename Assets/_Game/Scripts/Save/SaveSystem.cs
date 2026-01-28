using System;
using System.Globalization;
using System.IO;
using UnityEngine;

public static class SaveSystem
{
    private const string FILE_NAME = "save.json";

    // Dosya yolu
    private static string SavePath =>
        Path.Combine(Application.persistentDataPath, FILE_NAME);

    // Diskte tutacaðýmýz format (double -> string)
    [Serializable]
    private class SaveData
    {
        public string money;               // double saklama: string
        public PlayerState state;          // animals, unlockedAreas, lastUtcTicks vs.
    }

    public static bool HasSave()
    {
        return File.Exists(SavePath);
    }

    public static void Save(PlayerState state)
    {
        if (state == null) return;

        // Offline için timestamp güncelle (UTC)
        state.lastUtcTicks = DateTime.UtcNow.Ticks;

        var data = new SaveData
        {
            money = state.money.ToString("R", CultureInfo.InvariantCulture),
            state = state
        };

        string json = JsonUtility.ToJson(data, prettyPrint: false);

        // Atomic write: önce temp yaz, sonra replace
        string tempPath = SavePath + ".tmp";
        File.WriteAllText(tempPath, json);

        if (File.Exists(SavePath))
            File.Replace(tempPath, SavePath, null);
        else
            File.Move(tempPath, SavePath);
    }

    public static PlayerState Load()
    {
        if (!HasSave()) return null;

        try
        {
            string json = File.ReadAllText(SavePath);
            var data = JsonUtility.FromJson<SaveData>(json);

            if (data == null || data.state == null) return null;

            // money parse
            if (!string.IsNullOrWhiteSpace(data.money))
            {
                if (double.TryParse(data.money, NumberStyles.Float, CultureInfo.InvariantCulture, out double m))
                    data.state.money = m;
            }

            // null güvenliði
            data.state.animals ??= new System.Collections.Generic.List<AnimalState>();
            data.state.unlockedAreas ??= new System.Collections.Generic.List<string>();

            return data.state;
        }
        catch (Exception e)
        {
            Debug.LogError("Save Load Error: " + e.Message);
            return null;
        }
    }

    public static void Delete()
    {
        if (File.Exists(SavePath)) File.Delete(SavePath);
    }
}
