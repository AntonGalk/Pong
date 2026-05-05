using UnityEngine;

public class EnemyAI : MonoBehaviour
{
    [SerializeField] private GameSettings gameSettings;
    private float _playerSpeed;
    
    public GameObject ball;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _playerSpeed =  gameSettings.playerSpeed;
    }

    // Update is called once per frame
    void Update()
    {
        if (ball.transform.position.y > transform.position.y)
        {
            if (transform.position.y + 15f >= 100f) return;
            transform.Translate(Vector2.up * (_playerSpeed * Time.deltaTime));
        }
        if (ball.transform.position.y < transform.position.y)
        {
            if (transform.position.y - 15f <= -100f) return;
            transform.Translate(Vector2.down * (_playerSpeed * Time.deltaTime)); 
        }
    }
}
