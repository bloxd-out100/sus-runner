using UnityEngine;
using TMPro;

public class Timer : MonoBehaviour
{
    public float timeRemaining = 60f;
    public TMP_Text timerText;

    private bool stopped = false;

    void Update()
    {
        if (stopped) return;

        timeRemaining -= Time.deltaTime;

        if (timeRemaining <= 0)
        {
            timeRemaining = 0;
            stopped = true;
            // Don't set Time.timeScale here — PlayerController handles that
        }

        timerText.text = "Time: " + Mathf.Ceil(timeRemaining);
    }
}