using UnityEngine;

[CreateAssetMenu(fileName = "GameSettings", menuName = "Scriptable Objects/GameSettings")]
public class GameSettings : ScriptableObject
{
    public float ballDefaultSpeed;
    
    public float ballStatingSpeedIncreasePerWin;
    
    public float ballSpeedBounceIncreaseAmount;
    
    public float playerSpeed;
    
    public float paddleGripStrength;
}
