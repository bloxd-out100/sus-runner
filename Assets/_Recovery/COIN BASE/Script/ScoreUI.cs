using UnityEngine;
using TMPro;

public class ScoreUI : MonoBehaviour
{
    public PlayerController player;
    public TMP_Text scoreText;

    void Update()
    {
        scoreText.text = "Score: " + player.score;
    }
}