using System;
using UnityEngine;
using Random = UnityEngine.Random;

public class BallMovement : MonoBehaviour
{
    private Rigidbody2D rb;
    
    private float _ballDefaultSpeed;
    private float _ballSpeedIncrease;
    private float _ballStatingSpeedIncreasePerWin;
    
    [SerializeField] private GameSettings gameSettings;
    
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        _ballDefaultSpeed = gameSettings.ballDefaultSpeed;
        _ballSpeedIncrease = gameSettings.ballSpeedBounceIncreaseAmount;
        _ballStatingSpeedIncreasePerWin =  gameSettings.ballStatingSpeedIncreasePerWin;
        
        StartBallMovement(0);
    }

    public void StartBallMovement(int currentWinStreak)
    {
        float ballExtraStartSpeed = _ballStatingSpeedIncreasePerWin * currentWinStreak;
        
        float ballStatingSpeed = _ballDefaultSpeed + ballExtraStartSpeed;
        
        rb.linearVelocity = Vector3.zero;
        bool isRight = Random.value > 0.5f;

        float xVelocity;
        if (isRight)
        {
            xVelocity = 1f;
        }
        else
        {
            xVelocity = -1f;
        }
        
        float yVelocity = Random.Range(-2.5f, 2.5f);
        
        rb.linearVelocity = new Vector2(xVelocity * ballStatingSpeed, yVelocity) * ballStatingSpeed;
        
        Debug.Log(ballStatingSpeed);
    }

    private void OnCollisionEnter2D(Collision2D other)
    {
        // Ball X speed Increase
        if (other.gameObject.GetComponent<PlayerMovement>() || other.gameObject.GetComponent<EnemyAI>())
        {
            if (rb.linearVelocityX > 0)
            {
                rb.linearVelocityX += _ballSpeedIncrease;
            }
            if (rb.linearVelocityX < 0)
            {
                rb.linearVelocityX -= _ballSpeedIncrease;
            }
        }
        
        
        //Bounce Angle Stuff
        if (other.gameObject.GetComponent<PlayerMovement>())
        {
            PlayerMovement playerMovement = other.gameObject.GetComponent<PlayerMovement>();
            
            if (playerMovement.goingUp || playerMovement.goingDown)
            {
                if (playerMovement.goingUp && playerMovement.goingDown) return;
                
                AdjustBounceAngle(playerMovement, playerMovement.goingUp);
            }
        }
    }
    

    private void AdjustBounceAngle(PlayerMovement playerMovement, bool goingUp)
    {
        if (goingUp)
        {
            rb.linearVelocityY += playerMovement.paddleGripStrength;
        }
        if (!goingUp)
        {
            rb.linearVelocityY -= playerMovement.paddleGripStrength;
        }
    }
}
