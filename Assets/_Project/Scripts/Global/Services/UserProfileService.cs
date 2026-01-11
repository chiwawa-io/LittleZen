using Cysharp.Threading.Tasks;
using UnityEngine;
using Zenject;

public class UserProfileService : IUserProfileService, IInitializable
{
    private readonly ISaveService _saveService;
    private UserData _userData;

    public UserProfileService(ISaveService saveService)
    {
        _saveService = saveService;
    }

    public void Initialize()
    {
        _userData = _saveService.Load();
        
        if (_userData == null) 
        {
            Debug.Log("[UserProfileService] Creating new user profile");
            _userData = new UserData(); 
        }
    }

    public string CurrentUserName
    {
        get => _userData.userName;
        set
        {
            if (_userData.userName != value)
            {
                _userData.userName = value;
                Save();
            }
        }
    }

    public float MusicVolume
    {
        get => _userData.musicVolume;
        set
        {
            _userData.musicVolume = value;
            Save();
        }
    }
    public float SfxVolume { 
        get => _userData.sfxVolume;
        set
        {
            _userData.sfxVolume = value;
            Save();
        } 
    }
    
    public void SaveScore(GameType gameType, int score)
    {
        _userData.lastGameType = gameType;
        _userData.SetScore(gameType, score);
        Save();
    }

    public int GetHighScore(GameType gameType) => _userData.GetScore(gameType);

    public GameType GetLastGameType () => _userData.lastGameType;

    private void Save()
    {
        _saveService.SaveAsync(_userData).Forget();
    }
}
