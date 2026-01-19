
using UnityEngine;
using TMPro; // TextMeshPro namespace

public class Score_Manager : MonoBehaviour
{
    public TextMeshProUGUI scoreText; 
    
    [SerializeField]private AudioSource audioSource; 
    public int score = 0;

    int highscore = 0;
    void Start()
    {
        
        scoreText.text = "SCORE : 0";
        highscore = PlayerPrefs.GetInt("Highscore", 0);
    }

    // Update method should not modify the score or text
    void Update()
    {
        scoreText.text = "SCORE : " + score;
        if (score > highscore)
        {
            
        }
    }

    // Function to add points to the score
    public void AddToScore(int points)
    {
        score += points;
        
        if (audioSource != null)
        {
            audioSource.Play();
        }
    }

    private void FixedUpdate()
    {
            PlayerPrefs.SetInt("Highscore", score);
            highscore = score;
    }
}
