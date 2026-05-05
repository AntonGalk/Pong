using System;
using UnityEngine;

public class ScoreZone : MonoBehaviour
{
    [SerializeField] private bool playerScoreZone;
    
    [SerializeField] private ScoreManager scoreManager;


    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.GetComponent<BallMovement>())
        {
            if (playerScoreZone)
            {
                scoreManager.PlayerLost();
            }
            if (!playerScoreZone)
            {
                scoreManager.UpdateScore();
            }
        }
    }
}
