using UnityEngine;

[System.Serializable]
public class HighScoreData
{
    public string name;
    public int score;
    public string highScoreID;

    public HighScoreData(HighScore highScore)
    {
        name = highScore.name;
        score = highScore.score;
        highScoreID = highScore.highScoreID;
    }
}
