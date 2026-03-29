using UnityEngine;

public class OrbitCamera : MonoBehaviour
{
    public Transform target;
    public float distance = 5f;
    public float sensitivity = 100f;

    public float minY = -30f;
    public float maxY = 70f; 

    private float xRotation = 0f;
    private float yRotation = 0f;

    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;

        Vector3 angles = transform.eulerAngles;
        yRotation = angles.y;
        xRotation = angles.x;
    }

    void LateUpdate()
    {
        if (target == null) return;


        float mouseX = Input.GetAxis("Mouse X") * sensitivity * Time.deltaTime;
        float mouseY = Input.GetAxis("Mouse Y") * sensitivity * Time.deltaTime;

        yRotation += mouseX;
        xRotation -= mouseY;
        xRotation = Mathf.Clamp(xRotation, minY, maxY);


        Quaternion rotation = Quaternion.Euler(xRotation, yRotation, 0);

        Vector3 direction = rotation * new Vector3(0, 0, -distance);
        transform.position = target.position + direction;
        transform.LookAt(target);
    }
}
