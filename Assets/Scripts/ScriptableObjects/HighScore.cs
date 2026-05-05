using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.Serialization.Formatters.Binary;
using UnityEngine;

[CreateAssetMenu(fileName = "HighScores", menuName = "Scriptable Objects/HighScores")]
[Serializable]
public class HighScore : ScriptableObject
{
    
    public string name;
    public int score;
    public string highScoreID;

    public void SaveHighScore()
    {
        BinaryFormatter formatter = new BinaryFormatter();
        
        string path = Application.persistentDataPath + "/HighScore_" + highScoreID + ".txt";
        FileStream stream = new FileStream(path, FileMode.Create);
        
        HighScoreData highScoreData = new HighScoreData(this);
        
        formatter.Serialize(stream, highScoreData);
        
        stream.Close();
    }
    
    public void LoadHighScore()
    {
        HighScoreData highScoreData = FetchSavedHighScore();

        if (highScoreData == null)
        {
            SaveHighScore();
            HighScoreData initialHighScoreData = FetchSavedHighScore();
            name = initialHighScoreData.name;
            score = initialHighScoreData.score;
            return;
        }
        
        name = highScoreData.name;
        score = highScoreData.score;
    }
    
    public HighScoreData FetchSavedHighScore()
    {
        var path = Application.persistentDataPath + "/HighScore_" + highScoreID + ".txt";
        if (File.Exists(path))
        {
            BinaryFormatter formatter = new BinaryFormatter();
            
            FileStream stream = new FileStream(path, FileMode.Open);
            
            HighScoreData highScoreData = formatter.Deserialize(stream) as HighScoreData;
            
            stream.Close();
            
            return highScoreData;
        }
        else
        {
            return null;
        }
    }
}
