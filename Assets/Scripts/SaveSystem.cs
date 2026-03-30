using System;
using System.IO;
using System.Runtime.Serialization.Formatters.Binary;
using UnityEngine;

public static class SaveSystem
{
    public static void SavePlayer (PlayerData data)
    {
        string path = Application.persistentDataPath + "/cookiev2";
        if (File.Exists(path))
        {
            string newPath = path + "_" + DateTime.Now.ToString("yyyyMMddHHmmss");
            if (!File.Exists(newPath))
            {
                File.Move(path, path + "_" + DateTime.Now.ToString("yyyyMMddHHmmss"));
            }
        }
        
        File.WriteAllText(path, JsonUtility.ToJson(data));
    }

    public static PlayerData LoadPlayer()
    {
        string path = Application.persistentDataPath + "/cookiev2";
        if (File.Exists(path))
        {
            return JsonUtility.FromJson<PlayerData>(File.ReadAllText(path));
        }
        
        string legacyPath = Application.persistentDataPath + "/cookie";
        if (File.Exists(legacyPath))
        {
            Debug.LogWarning("Legacy save file loading with BinaryFormatter");
            BinaryFormatter formatter = new BinaryFormatter();
            FileStream stream = new FileStream(legacyPath, FileMode.Open);

            PlayerData data = formatter.Deserialize(stream) as PlayerData;
            stream.Close();
            return data;
        }

        return null;
    }
}