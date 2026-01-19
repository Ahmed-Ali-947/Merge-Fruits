
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
public class Game_Manager : MonoBehaviour
{
    public GameObject restartPanel;
    public TextMeshProUGUI tryAgainT;

    Score_Manager scoreManager;

    int highscore = 0;
    // Start is called before the first frame update
    void Start()
    {
        PlayerPrefs.GetInt("Highscore", 0);
        restartPanel.SetActive(false);
    }

    // Update is called once per frame
    

    public void  Restart_Game()
    {
        string scene_Name=SceneManager.GetActiveScene().name;
        SceneManager.LoadScene(scene_Name);
    }

    public void GameOver()
    {
        if (scoreManager != null)
        {
            if(scoreManager.score >  highscore)
            {
                highscore = scoreManager.score;
                PlayerPrefs.SetInt("Highscore", highscore);
                tryAgainT.text = "Congrats\nNew Highscore";
            }       
            
        }
        else
        {
            tryAgainT.text = "Oops\nTry Again";

        }
        restartPanel.SetActive(true);

    }
}
