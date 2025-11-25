using System;
using TMPro;
using UnityEngine;

public class Timer : MonoBehaviour
{
    public TextMeshProUGUI timer;
    public float currentTime;
    public bool stopwatch = true;
    private void Update()
    {
        if (stopwatch)
        {
            currentTime = currentTime + Time.deltaTime;
            TimeSpan time = TimeSpan.FromSeconds(currentTime);
            timer.text = time.ToString(@"mm\:ss\:fff");
        }
    }
}
