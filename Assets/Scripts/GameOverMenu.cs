using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;


public class GameOverMenu : MonoBehaviour
{
    [SerializeField] private Button retryButton;
    [SerializeField] private Button exitToMenuButton;
    
    [SerializeField] private GameObject gameOverMenuObject;
    
    [SerializeField] private HighScore[] highScore;
    
    void Start()
    {
        retryButton.onClick.AddListener(Retry);
        exitToMenuButton.onClick.AddListener(ExitToMenu);
    }

    private void Retry()
    {
        SubmitScore();
        ResetPlayerScore();
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        Time.timeScale = 1;
    }

    private void ExitToMenu()
    {
        SubmitScore();
        ResetPlayerScore();
        SceneManager.LoadScene("MainMenu");
        Time.timeScale = 1;
    }

    private void SubmitScore()
    {
        highScore[3].name = GameData.playerName;
        highScore[3].score = GameData.playerScore;
            
        if (highScore[3].score > highScore[0].score)
        {
            highScore[2].score = highScore[1].score;
            highScore[2].name = highScore[1].name;
            SaveNewScoresForIndex(2);
            
            highScore[1].score = highScore[0].score;
            highScore[1].name = highScore[0].name;
            SaveNewScoresForIndex(1);
            
            highScore[0].score =  highScore[3].score;
            highScore[0].name =  highScore[3].name;
            SaveNewScoresForIndex(0);
            
            return;
        }

        if (highScore[3].score > highScore[1].score)
        {
            highScore[2].score = highScore[1].score;
            highScore[2].name = highScore[1].name;
            SaveNewScoresForIndex(2);

            highScore[1].score = highScore[3].score;
            highScore[1].name = highScore[3].name;
            SaveNewScoresForIndex(1);

            return;
        }

        if (highScore[3].score > highScore[2].score)
        {
            highScore[2].score = highScore[3].score;
            highScore[2].name = highScore[3].name;
            SaveNewScoresForIndex(2);
            
            return;
        }
    }
    
    private void SaveNewScoresForIndex(int index)
    {
        highScore[index].SaveHighScore();
    }

    private void ResetPlayerScore()
    {
        GameData.playerScore = 0;
    }
}
