using UnityEngine;

public class CameraController : MonoBehaviour
{
    public Transform target;
    public float distance = 5f;
    public float height = 2f;
    public float sensitivity = 3f;

    private float rotationY = 0f;

    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void LateUpdate()
    {
        // Ne rotiramo kameru tokom pauze
        if (Time.timeScale == 0f) return;

        rotationY += Input.GetAxis("Mouse X") * sensitivity;

        Quaternion rotation = Quaternion.Euler(0, rotationY, 0);
        Vector3 offset = rotation * new Vector3(0, height, -distance);
        transform.position = target.position + offset;
        transform.LookAt(target.position + Vector3.up * 1f);
    }
}