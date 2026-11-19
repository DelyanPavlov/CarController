using Unity.Properties;
using UnityEngine;

public class WheelRayCaster : MonoBehaviour
{
    private float maxDistance, springRate, damping;
    private Rigidbody carBody;


    void FixedUpdate()
    {
        carBody = this.transform.parent.GetComponent<Rigidbody>();
        CarData carInfo = this.transform.parent.GetComponent<CarData>();
        maxDistance = carInfo.maxDistance;
        springRate = carInfo.springRate;
        damping = carInfo.damping;


        Vector2 move = carInfo.input.action.ReadValue<Vector2>();
        float forwardBack = -move.y;
        if (move != Vector2.zero) Debug.Log(move.y);


        RaycastHit hit;
        if (Physics.Raycast(transform.position, transform.TransformDirection(-Vector3.up), out hit, maxDistance))
        {
            Debug.DrawRay(transform.position, transform.TransformDirection(-Vector3.up) * hit.distance, Color.yellow);
            float velocity = carBody.GetPointVelocity(this.transform.position).y;
            float force = (maxDistance - hit.distance) * springRate;
            float damperForce = -damping * velocity;
            carBody.AddForceAtPosition(new Vector3(0, force + damperForce, 0), transform.position);
        }
        else
        {
            Debug.DrawRay(transform.position, transform.TransformDirection(-Vector3.up) * 1 * maxDistance, Color.green);
        }
        Vector2 direction = new Vector2 (carInfo.speed * forwardBack * transform.eulerAngles.x, carInfo.speed * forwardBack * transform.rotation.eulerAngles.y);
        carBody.AddForceAtPosition(carInfo.speed * forwardBack * (transform.forward + new Vector3(1, 0, 0)), transform.position, ForceMode.Acceleration);

    }
}
