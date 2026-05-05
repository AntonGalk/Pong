using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class PauseMenu : MonoBehaviour
{
    [SerializeField] private Button continueButton;
    [SerializeField] private Button exitToMenuButton;
    
    [SerializeField] private GameObject pauseMenuObject;
    
    
    void Start()
    {
        continueButton.onClick.AddListener(() => Unpause());
        exitToMenuButton.onClick.AddListener(() => ExitToMenu());
    }

    
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape) || Input.GetKeyDown(KeyCode.P))
        {
            if (!pauseMenuObject.activeSelf)
            {
                Pause();
            }
        }
    }

    private void Pause()
    {
        pauseMenuObject.SetActive(true);
        Time.timeScale = 0;
    }
    
    private void Unpause()
    {
        Time.timeScale = 1;
        pauseMenuObject.SetActive(false);
    }

    private void ExitToMenu()
    {
        Unpause();
        SceneManager.LoadScene("MainMenu");
    }
}
