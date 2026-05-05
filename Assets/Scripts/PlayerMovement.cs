using System;
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private GameSettings gameSettings;
    
    private float _playerSpeed;

    [NonSerialized] public float paddleGripStrength;
    
    [NonSerialized] public bool goingUp;
    [NonSerialized] public bool goingDown;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _playerSpeed =  gameSettings.playerSpeed;
        paddleGripStrength = gameSettings.paddleGripStrength;        
    }

    // Update is called once per frame
    void Update()
    {
        goingUp = Input.GetKey(KeyCode.W);
        goingDown = Input.GetKey(KeyCode.S);

        if (goingUp && goingDown) return;
        if (goingUp)
        {
            if (transform.position.y + 15f >= 100f) return;
            transform.Translate(Vector2.up * (_playerSpeed * Time.deltaTime));
        }
        if (goingDown)
        {
            if (transform.position.y - 15f <= -100f) return;
            transform.Translate(Vector2.down * (_playerSpeed * Time.deltaTime));
        }
    }
}
