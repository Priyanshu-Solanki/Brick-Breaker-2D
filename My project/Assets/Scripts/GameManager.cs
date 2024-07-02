using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;

    public GameObject menuScreen;
    public GameObject gameScreen;
    public GameObject gameOverScreen;


    [SerializeField] GameObject paddle;
    [SerializeField] GameObject ball;


    public Text scoreText;
    public Text bestScoreText1;
    public Text bestScoreText2;
    public bool gameStarted = false;
    private void Awake()
    {
        if (instance == null)
            instance = this;

        UpdateBestScore();
    }
    public void PlayGame()
    {
        paddle.transform.position = new Vector2(0, -3.9f);
        GameObject b = Instantiate(ball, ball.transform.position, Quaternion.identity);
        b.transform.parent = paddle.transform;

        gameStarted = true;
        BrickSpawner.instance.SpawnBricks();
        menuScreen.SetActive(false);
        gameOverScreen.SetActive(false);
        gameScreen.SetActive(true);
        ScoreManager.instance.score = -1;
        ScoreManager.instance.cnt = -1;
        ScoreManager.instance.UpdateScore();
    }

    public void GameOver()
    {
        gameStarted = false;
        gameOverScreen.SetActive(true);
        gameScreen.SetActive(false);
        BrickSpawner.instance.DestroyAllBricks();
        
        if(PlayerPrefs.HasKey("BestScore"))
        {
            if(PlayerPrefs.GetInt("BestScore") < ScoreManager.instance.score)
            {
                PlayerPrefs.SetInt("BestScore", ScoreManager.instance.score);
            }
        }
        else
        {
            PlayerPrefs.SetInt("BestScore", ScoreManager.instance.score);
        }

        UpdateBestScore();
        UpdateScore();
    }

    public void UpdateBestScore()
    {
        bestScoreText1.text = PlayerPrefs.GetInt("BestScore").ToString();
        bestScoreText2.text = PlayerPrefs.GetInt("BestScore").ToString();
    }

    public void UpdateScore()
    {
        scoreText.text = ScoreManager.instance.score.ToString();
    }
    public void MenuBtn()
    {
        SceneManager.LoadScene(0);
    }

    public void QuitBtn()
    {
        Application.Quit();
    }
}
