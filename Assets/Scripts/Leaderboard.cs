using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class Leaderboard : MonoBehaviour
{
    [SerializeField] private HighScore[] highScore;
    [SerializeField] private TextMeshProUGUI[] names;
    [SerializeField] private TextMeshProUGUI[] scores;



    void Awake()
    {
        foreach (HighScore i in highScore)
        {
            i.LoadHighScore();
        }
    }

    private void Start()
    {
        int index = -1;
        foreach (var i in highScore)
        {
            index++;
            if (i.score == 0)
            {
                names[index].gameObject.SetActive(false);
                scores[index].gameObject.SetActive(false);
            }
            
            names[index].text = i.name;
            scores[index].text = i.score.ToString();
        }
    }

}

