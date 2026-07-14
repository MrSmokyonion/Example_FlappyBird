using System;
using System.Collections;
using TMPro;
using UnityEngine;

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
    
    
}
