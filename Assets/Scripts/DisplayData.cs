using TMPro;
using Unity.VisualScripting;
using UnityEditor.Overlays;
using UnityEngine;
using UnityEngine.UI;

public class DisplayData : MonoBehaviour
{
    public Text carSpeed;
    public Text FL;
    public Text FR;
    public Text BL;
    public Text BR;
    public void DisplaySpeed(Vector3 speed)
    {
        carSpeed.text = Mathf.Abs(speed.x + speed.y + speed.z).ToString("F2");
    }

    public void DisplayGrip(float gripForce, string name)
    {

    }
}
