using System;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

public class MainMenu : MonoBehaviour
{
    [SerializeField] private Button startButton;
    [SerializeField] private Button exitButton;
    [SerializeField] private TMP_InputField nameField;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        startButton.onClick.AddListener(StartGame);
        
        exitButton.onClick.AddListener(Application.Quit);
        
        nameField.onValueChanged.AddListener(UpdateName);
    }

    private void StartGame()
    {
        if (GameData.playerName == null) return;
        
        SceneManager.LoadScene("Gameplay");
    }

    private void UpdateName(string enteredPlayerName)
    {
        GameData.playerName = enteredPlayerName;
    }
}
