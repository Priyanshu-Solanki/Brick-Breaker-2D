using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
public class ScoreManager : MonoBehaviour
{
    public static ScoreManager instance;

    public Text scoreText;
    public int score;

    public int cnt;

    public bool spawn = false;
    private void Awake()
    {
        if (instance == null)
            instance = this;
    }

    // Update is called once per frame
    void Update()
    {
        if(cnt == 30)
        {
            BrickSpawner.instance.SpawnBricks();
            cnt = 0;
        }
    }

    public void UpdateScore()
    {
        score++;
        cnt++;
        scoreText.text = score.ToString();
    }
}
