using System;
using TMPro;
using UnityEngine;

public class ScoreManager : MonoBehaviour
{
    [NonSerialized] public int score = 0;
    [SerializeField] private TextMeshProUGUI scoreText;

    [SerializeField] private GameManager gameManager;
    
    [SerializeField] private AudioSource scoreSound;

    public void UpdateScore()
    {
        score++;
        scoreSound.Play();
        scoreText.text = "Winstreak: " + score;
        GameData.playerScore = score;
        gameManager.ResetGame(score);
    }

    public void PlayerLost()
    {
        gameManager.PlayerLost();
    }
}
