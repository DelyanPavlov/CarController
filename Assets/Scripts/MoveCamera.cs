using UnityEngine;

public class MoveCamera : MonoBehaviour
{
    public Transform target;
    public float distance = 5f;
    public float height = 3.5f;
    public float positionSmooth = 10f;
    public float rotationSmooth = 10f;
    public Vector3 temp;

    void LateUpdate()
    {
        if (target == null)
            return;

        // Position behind the model
        Vector3 desiredPosition = target.position - (-target.forward) * distance + Vector3.up * height;

        transform.position = Vector3.Lerp(
            transform.position,
            desiredPosition,
            positionSmooth * Time.deltaTime
        );

        Vector3 lookDirection = target.position + Vector3.up * 1.2f
                              - transform.position;

        Quaternion desiredRotation =
            Quaternion.LookRotation(lookDirection);

        transform.rotation = Quaternion.Slerp(
            transform.rotation,
            desiredRotation,
            rotationSmooth * Time.deltaTime
        );
    }
}
