using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ScoreManager : MonoBehaviour
{
    public TextMeshProUGUI scoreText;

    public GameObject gameOverScreen;
    PickupManager pickups;

    int totalPickups;
    int score = 0;


    private void Start()
    {
        pickups = FindObjectOfType<PickupManager>();
        totalPickups = pickups.amount;
        UpdateScore();
    }

    public void CollectPickup()
    {
        score++;
        UpdateScore();

        if (score >= totalPickups)
        {
            gameOverScreen.SetActive(true);
            Time.timeScale = 0f;
        }
    }

    public void UpdateScore()
    {
        scoreText.text = "Skor: " + score.ToString();
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
