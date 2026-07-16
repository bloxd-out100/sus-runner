using UnityEngine;
using TMPro;

public class Score : MonoBehaviour
{
    public CapsuleMovement player;
    public TMP_Text scoreText;

    void Update()
    {
        scoreText.text = "Score: " + player.score;
    }
}