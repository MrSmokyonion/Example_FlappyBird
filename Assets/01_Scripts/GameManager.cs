using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;

    private void Awake()
    {
        if (instance == null)
            instance = this;
    }



    public int score;
    public float timer;

    public GameObject gameoverUI;
    public TMP_Text scoreText;
    public TMP_Text bestScoreText;


    private void Start()
    {
        score = 0;
        StartCoroutine(StartTimer());
    }

    public void AddScore(int i)
    {
        score += i;
    }



    public void GameOver()
    {
        scoreText.text = score.ToString();
        gameoverUI.SetActive(true);
        
        
        int currentScore = score;
        int bestScore = PlayerPrefs.GetInt("BestScore");

        if (currentScore > bestScore)
        {
            bestScore = currentScore;
        }
        
        PlayerPrefs.SetInt("BestScore", bestScore);
        
        bestScoreText.text = bestScore.ToString();
    }









    private IEnumerator StartTimer()
    {
        timer = 0;
        
        while (true)
        {
            yield return new WaitForSeconds(1);
            timer++;
        }
    }




    public void OnRestartButton()
    {
        SceneManager.LoadScene(1);
    }

    public void OnTitleButton()
    {
        SceneManager.LoadScene(0);
    }







}
