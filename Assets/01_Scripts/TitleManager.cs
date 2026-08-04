 using TMPro;
 using UnityEngine;
 using UnityEngine.SceneManagement;

 public class TitleManager : MonoBehaviour
{
    public TMP_Text bestScoreText;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        int bestScore = PlayerPrefs.GetInt("BestScore");
        bestScoreText.text = bestScore.ToString();
    }

    public void OnStartButton()
    {
        SceneManager.LoadScene(1);
    }

    public void OnExitButton()
    {
        Application.Quit();
    }
}
