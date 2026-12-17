//https://chatgpt.com/share/6b240902-40b4-83ec-86b8-c67deb2046fa
// https://chatgpt.com/share/6b2408d5-9100-83ec-a72f-b4046e575880
using UnityEngine;

public class EnemyBillboard : MonoBehaviour
{
    [SerializeField] private Camera arCamera;

    private Transform selectedPlane;

    public void Initialize(Camera camera, Transform plane)
    {
        arCamera = camera;
        selectedPlane = plane;
    }

    private void LateUpdate()
    {
        if (arCamera == null)
            return;

        Vector3 upDirection = selectedPlane != null
            ? selectedPlane.up
            : Vector3.up;

        Vector3 direction =
            arCamera.transform.position - transform.position;

        direction = Vector3.ProjectOnPlane(
            direction, upDirection);

        if (direction.sqrMagnitude < 0.001f)
            return;

        transform.rotation =
            Quaternion.LookRotation(direction, upDirection);
    }
}
