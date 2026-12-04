using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform target;          //hero takip, target hero btw
    public float smoothTime = 0.15f;  //ne kadar kucukse o kadar cok takip eder
    public Vector3 offset = new Vector3(0f, 1f, -10f);

    Vector3 velocity;

    void LateUpdate()
    {
        if (target == null) return;

        Vector3 hedef = target.position + offset;
        transform.position = Vector3.SmoothDamp(transform.position, hedef, ref velocity, smoothTime);
    }
}