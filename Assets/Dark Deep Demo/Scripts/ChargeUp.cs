using UnityEngine;
using UnityEngine.UI;

public class ChargeUp : MonoBehaviour
{
    public float progress = 0;
    public Image image;
    Color lerpedColor = Color.red;

    private void FixedUpdate()
    {
        
        if (Input.GetMouseButton(0))
        {
            if(progress < 1)
            {
                progress += .1f;
                lerpedColor = Color.Lerp(Color.red, Color.green, Mathf.PingPong(progress, 1));
                image.fillAmount = progress;
                image.color = lerpedColor;
            }
        }
        else
        {
            if (progress > 0)
            {
                progress -= .1f;
                lerpedColor = Color.Lerp(Color.red, Color.green, Mathf.PingPong(progress, 1));
                image.fillAmount = progress;
                image.color = lerpedColor;
            }
        }    
    }

}
