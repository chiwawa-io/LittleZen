using UnityEngine;
using System.IO;
using Cysharp.Threading.Tasks;

public class JsonSaveService : ISaveService
{
    private const string FileName = "game_save.json";
    private readonly string _filePath;

    public JsonSaveService()
    {
        _filePath = Path.Combine(Application.persistentDataPath, FileName);
    }

    public UserData Load()
    {
        if (!File.Exists(_filePath))
        {
            return new UserData(); // Return fresh data if no file exists
        }

        try
        {
            string json = File.ReadAllText(_filePath);
            return JsonUtility.FromJson<UserData>(json);
        }
        catch (System.Exception e)
        {
            Debug.LogError($"Failed to load save file: {e.Message}");
            return new UserData();
        }
    }

    public async UniTask SaveAsync(UserData data)
    {
        await UniTask.RunOnThreadPool(() =>
        {
            var json = JsonUtility.ToJson(data, true); 
            File.WriteAllText(_filePath, json);
        });
        
        Debug.Log("Game Saved!");
    }
}