using TMPro;
using UnityEngine;

public class ResetCounter : MonoBehaviour
{
    public TextMeshProUGUI resetCounterText;
    public int resetCounter = 0;
    public void UpdateResetCounterText()
    {
        resetCounterText.text = $"Resets:{resetCounter}";
    }
}
