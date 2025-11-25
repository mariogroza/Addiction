using System;
using TMPro;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.SocialPlatforms.Impl;
using UnityEngine.UIElements;

public class ScoreManager : MonoBehaviour
{
    public float BaseScore = 10000f;
    public float TimeWeight = 5f;
    public int DeathWeight = 500;
    float finalTime;
    int finalResets;
    public Timer timer;
    public ResetCounter resetCounter;
    public TextMeshProUGUI score;
    float highScore;

    private void Start()
    {
        PlayerPrefs.SetFloat("fastestTime", 10000000);
        score.enabled = false;
    }

    public void CalculateAndShowFinalScore()
    {
        float timePenalty = TimeWeight * timer.currentTime;
        float deathPenalty = (float)DeathWeight * resetCounter.resetCounter;

        float rawScore = BaseScore - timePenalty - deathPenalty;

        float finalScore = Mathf.Max(0f, rawScore);

        finalScore = Mathf.Round(finalScore);

        int maxScore = (int)Mathf.Max(PlayerPrefs.GetInt("highScore"), finalScore);

        PlayerPrefs.SetInt("highScore", maxScore);

        timer.stopwatch = false;

        float leastTime = Mathf.Min(PlayerPrefs.GetFloat("fastestTime"), timer.currentTime);

        PlayerPrefs.SetFloat("fastestTime",leastTime);

        TimeSpan time = TimeSpan.FromSeconds(leastTime);
        string aux = time.ToString(@"mm\:ss\:fff");

        score.text = "Score: "+ finalScore.ToString() + "\n" + "Highscore: " + PlayerPrefs.GetInt("highScore") + "\n" + "Fastest Time: " + aux;
        score.enabled = true;
    }
    public void DisableAndSaveFinalScore()
    {
        
        timer.currentTime = 0f;
        timer.stopwatch = true;
        score.enabled = false;
    }
}
