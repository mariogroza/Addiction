using DarkDeepDemo;
using System.Xml.Schema;
using UnityEngine;
using UnityEngine.UI;

public class BulletUI : MonoBehaviour
{
    public Image image;
    public void bulletUIUpdate()
    { 
        image.fillAmount -= .25f; 
    }
    public void resetBulletUI()
    {
        image.fillAmount = 1;
    }
    
}
