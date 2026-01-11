using System;
using System.Collections.Generic;

[Serializable]
public class Score
{
    public GameType ScoreByGameType;
    public int HighScore;
}

[Serializable]
public enum GameType
{
    MathGame,
    MatchGame,
    DurakGame
}

[Serializable]
public class UserData
{
    public string userName = "Username";
    public float musicVolume = 1.0f;
    public float sfxVolume = 1.0f;
    public GameType lastGameType;
    
    public List<Score> scores = new();

    public void SetScore(GameType gameType, int score)
    {
        var existing = scores.Find(x => x.ScoreByGameType == gameType);
        if (existing != null)
        {
            if (score > existing.HighScore) existing.HighScore = score;
        }
        else
        {
            scores.Add(new Score { ScoreByGameType = gameType, HighScore = score });
        }
    }

    public int GetScore(GameType gameType)
    {
        var existing = scores.Find(x => x.ScoreByGameType == gameType);
        return existing != null ? existing.HighScore : 0;
    }
}