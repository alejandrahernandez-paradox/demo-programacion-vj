using UnityEngine;
public class CameraFollow : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Transform target;

    [Header("Position relative to Player")]
    [SerializeField] private Vector3 localOffset = new Vector3(0f, 2f, -4f);
    [SerializeField] private float followSpeed = 10f;

    [Header("Look")]
    [SerializeField] private bool lookAtTarget = true;
    [SerializeField] private float lookHeight = 1.2f;

    private void LateUpdate()
    {
        if (target == null) return;

        Vector3 desiredPosition = target.TransformPoint(localOffset);

        transform.position = Vector3.Lerp(transform.position, desiredPosition, followSpeed * Time.deltaTime);

        if (lookAtTarget)
        {
            Vector3 lookPosition = target.position + Vector3.up * lookHeight;
            transform.LookAt(lookPosition);
        }
    }
}
