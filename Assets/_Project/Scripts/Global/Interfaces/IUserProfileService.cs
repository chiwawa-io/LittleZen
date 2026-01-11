public interface IUserProfileService 
{
    string CurrentUserName { get; set; }
    
    float MusicVolume { get; set; }
    float SfxVolume { get; set; }

    void SaveScore(GameType gameType, int score);
    int GetHighScore(GameType gameType);
    
    GameType GetLastGameType();
}
