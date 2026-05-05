using System;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    [SerializeField] private GameObject player;
    [SerializeField] private GameObject ball;
    [SerializeField] private GameObject ai;
    
    private Transform playerDefaultTransform;
    private Transform aiDefaultTransform;
    
    [SerializeField] private GameObject gameOverMenu;


    private void Start()
    {
        playerDefaultTransform =  player.GetComponent<Transform>();
        aiDefaultTransform = ai.GetComponent<Transform>();
    }
    
    public void ResetGame(int currentWinStreak)
    {
        player.transform.position = playerDefaultTransform.position;
        
        ai.transform.position = aiDefaultTransform.position;
        
        ball.transform.position = new Vector2(0, 0);

        ball.GetComponent<BallMovement>().StartBallMovement(currentWinStreak);
    }

    public void PlayerLost()
    {
        Time.timeScale = 0;
        gameOverMenu.SetActive(true);
    }
}
