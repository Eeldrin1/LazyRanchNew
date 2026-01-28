using System;
using System.IO;
using System.Text;
using UnityEngine;

public class FileHandler
{
    private readonly string dirPath;
    private readonly string fileName;

    public FileHandler(string dirPath, string fileName)
    {
        this.dirPath = dirPath;
        this.fileName = fileName;
    }

    public void Save(SaveData data)
    {
        try
        {
            if (!Directory.Exists(dirPath))
                Directory.CreateDirectory(dirPath);

            string fullPath = Path.Combine(dirPath, fileName);

            data.unixTimeUtc = DateTimeOffset.UtcNow.ToUnixTimeSeconds();

            string json = JsonUtility.ToJson(data, prettyPrint: false);
            byte[] bytes = Encoding.UTF8.GetBytes(json);

            // Tek seferde yaz (küçük data -> hýzlý)
            File.WriteAllBytes(fullPath, bytes);
        }
        catch (Exception e)
        {
            Debug.LogError($"Save failed: {e}");
        }
    }

    public SaveData Load()
    {
        try
        {
            string fullPath = Path.Combine(dirPath, fileName);
            if (!File.Exists(fullPath))
                return null;

            byte[] bytes = File.ReadAllBytes(fullPath);
            string json = Encoding.UTF8.GetString(bytes);

            return JsonUtility.FromJson<SaveData>(json);
        }
        catch (Exception e)
        {
            Debug.LogError($"Load failed: {e}");
            return null;
        }
    }

    public bool HasSave()
    {
        string fullPath = Path.Combine(dirPath, fileName);
        return File.Exists(fullPath);
    }

    public void Delete()
    {
        string fullPath = Path.Combine(dirPath, fileName);
        if (File.Exists(fullPath)) File.Delete(fullPath);
    }
}
