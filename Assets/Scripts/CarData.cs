using UnityEngine;
using UnityEngine.InputSystem;

public class CarData : MonoBehaviour
{
    public float maxDistance;
    public float springRate;
    public float damping;
    public float engineForce;
    public float breakForce;
    public float steeringAngle;
    public float tireSideGrip;

    public InputActionReference input;
    public DisplayData display;

    private void FixedUpdate()
    {
        display.DisplaySpeed(GetComponent<Rigidbody>().linearVelocity);
    }
}
