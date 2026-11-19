using UnityEngine;
using UnityEngine.InputSystem;

public class CarData : MonoBehaviour
{
    public float maxDistance;
    public float springRate;
    public float damping;
    public float speed;
    public float breakForce;
    public float steeringAngle;

    public InputActionReference input;
}
