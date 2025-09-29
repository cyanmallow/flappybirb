using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class LogicScript : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public float playerScore = 0;
    public Text scoreText;
    public GameObject gameOverScreen;
    public bool isAlive = true;
    public float highScore = 0;
    public Text highScoreText;
    public AudioSource tingSound;
    public AudioClip tingClip;

    void Start()
    {
        highScore = PlayerPrefs.GetFloat("highScore", 0);
        Application.targetFrameRate = 60;

    }

    [ContextMenu("AddScore")]
    public void addScore()
    {
        if (isAlive == true)
        {
            playerScore += 1;
            scoreText.text = playerScore.ToString();
            tingSound.PlayOneShot(tingClip);
        }
    }

    public void restartGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        playerScore = 0;
    }



    public void saveHighScore()
    {
        if (playerScore > highScore)
        {
            highScore = playerScore;
            PlayerPrefs.SetFloat("highScore", highScore);
            PlayerPrefs.Save();
        }
    }

    public void displayHighScore()
    {
        highScoreText.text = "High Score: " + PlayerPrefs.GetFloat("highScore", 0).ToString();
        Debug.Log("High Score: " + PlayerPrefs.GetFloat("highScore", 0).ToString());

    }

    public void gameOver()
    {
        gameOverScreen.SetActive(true);
        saveHighScore();
        displayHighScore();
    }
}
