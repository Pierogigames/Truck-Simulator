using UnityEngine;

public class trafficAi : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float speed = 100f;
    [SerializeField] private float rotationSpeed;

    [Header("Path")]
    [SerializeField] private GameObject target;
    [SerializeField] private Transform targetRotation;

    [Header("Wheels")]
    [SerializeField] private GameObject[] wheelObjects;

    private WheelCollider[] wheelColliders;

    private GameObject previousTarget;
    private trafficPoint currentPoint;
    private Rigidbody rb;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        wheelColliders = new WheelCollider[wheelObjects.Length];

        for (int i = 0; i < wheelObjects.Length; i++)
        {
            wheelColliders[i] = wheelObjects[i].GetComponent<WheelCollider>();
        }
    }

    private void Update()
    {
        MoveForward();
        RotateTowardsTarget();
        CheckWaypointReached();
        CheckObstacle();
        RotateWheels();
    }

    private void MoveForward()
    {
        SetMotorTorque(speed);
    }

    private void RotateWheels()
    {
        float speed = rb.velocity.magnitude * 3.6f;
        for (int i = 0; i < wheelObjects.Length; i++)
        {
            wheelObjects[i].transform.Rotate(speed, 0f, 0f);
        }
    }

    private void RotateTowardsTarget()
    {
        if (target == null) return;

        targetRotation.LookAt(target.transform, transform.up);

        transform.rotation = Quaternion.Slerp(
            transform.rotation,
            targetRotation.rotation,
            rotationSpeed * Time.deltaTime
        );
    }

    private void CheckWaypointReached()
    {
        if (target == null) return;

        float distance = Vector3.Distance(transform.position, target.transform.position);

        if (distance < 2f)
        {
            currentPoint = target.GetComponent<trafficPoint>();
            target = currentPoint.connections[FindNewConnection()];
        }
    }

    private void CheckObstacle()
    {
        RaycastHit hit;

        Vector3 rayStart = transform.position + Vector3.up * 0.5f;

        if (Physics.Raycast(rayStart, transform.forward, out hit, 15f))
        {
            if (hit.transform.CompareTag("truck") || hit.transform.CompareTag("car"))
                ApplyBrakes(50f);
            else
                ApplyBrakes(0f);
        }
        else
        {
            ApplyBrakes(0f);
        }
    }

    private void SetMotorTorque(float torque)
    {
        foreach (var wheel in wheelColliders)
        {
            wheel.motorTorque = torque / 5f;
        }
    }

    private void ApplyBrakes(float force)
    {
        foreach (var wheel in wheelColliders)
        {
            wheel.brakeTorque = force;
        }
    }

    private int FindNewConnection()
    {
        int index = Random.Range(0, currentPoint.connections.Length);

        if (currentPoint.connections[index] != previousTarget)
        {
            previousTarget = target;
            return index;
        }

        return FindNewConnection();
    }
}
