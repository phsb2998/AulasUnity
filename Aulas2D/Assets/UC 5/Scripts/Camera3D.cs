using UnityEngine;

public class Camera3D : MonoBehaviour
{
    public Transform target;

    [Min(0f)] public float sensitivity = 3f;
    public float rotationSpeed = 90f;
    public float verticalClamp = 90f;
    private float currentV_ = 0f;
    private float currentH_ = 0f;

    private void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
    }

    private void Update()
    {
        float mouseX = Input.GetAxis("Mouse X");
        float mouseY = Input.GetAxis("Mouse Y");

        float mult = sensitivity * rotationSpeed * Time.deltaTime;

        currentH_ += mouseX * mult;
        currentV_ = Mathf.Clamp(currentV_ - mouseY * mult, -verticalClamp, verticalClamp);

        ClampHorizontal();
        RotateCamera(currentH_, currentV_);
    }

    private void ClampHorizontal()
    {
        if (currentH_ > 360f) currentH_ -= 360f;
        if (currentH_ < 0f) currentH_ += 360f;
    }

    private void RotateCamera(float horizontal, float vertical)
    {
        transform.localRotation = Quaternion.identity;
        target.localRotation = Quaternion.identity;

        transform.Rotate(Vector3.right, vertical, Space.Self);
        target.Rotate(Vector3.up, horizontal, Space.Self);
    }
}
