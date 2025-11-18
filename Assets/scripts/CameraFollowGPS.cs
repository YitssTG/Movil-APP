using UnityEngine;

public class CameraFollowGPS : MonoBehaviour
{
    public Transform target;
    public Vector3 offset = new Vector3(0, 13, -6);
    public float smooth = 5f;

    void LateUpdate()
    {
        if (target == null) return;

        Vector3 desiredPos = target.position + offset;
        transform.position = Vector3.Lerp(transform.position, desiredPos, Time.deltaTime * smooth);

        transform.LookAt(target);
    }
}
