using UnityEngine;
using UnityEngine.UI;

public class truckController : MonoBehaviour
{
    [Header("movement")]
    [SerializeField] private float steerAngle = 30f;
    [SerializeField] private float maxMotorForce = 2000f;
    [SerializeField] private float acceleration = 5f;
    [SerializeField] private float maxSpeed = 120f;
    [SerializeField] private float brakeForce = 4000f;
    [SerializeField] private WheelCollider[] wheels;
    [SerializeField] private Transform[] WheelTransform;

    public float speed;
    private float currentMotorForce;
    private Rigidbody rb;


    [Header("UI")]
    [SerializeField] private Text speedTxt;

    [Header("trailer")]
    [SerializeField] private Transform trailer;
    [SerializeField] private float trailerDelay;

    private float direction;

    [Header("penalty")]
    public float speedLimit;

    private ratingSystem rating;
    private bool speedCheck = false;
    


    void Start()
    {
        rating = GameObject.FindGameObjectWithTag("rating").GetComponent<ratingSystem>();
        rb = GetComponent<Rigidbody>();
        rb.centerOfMass = new Vector3(0, -1f, 0);
    }

    void FixedUpdate()
    {
        trailer.position = transform.position + new Vector3(0,0.3f,0);
        direction = Vector3.Dot(rb.velocity, transform.forward);

        float throttle = Input.GetAxis("Vertical");
        float steer = Input.GetAxis("Horizontal");

        HandleMotor(throttle);
        HandleSteering(steer);
        trailerRotation();
        SpeedLimitController();
    }

    private void HandleMotor(float throttle)
    {
        speed = rb.velocity.magnitude * 3.6f; 
        speedTxt.text = Mathf.Round(speed).ToString() + " km/h";
        wheelsSpeed(speed * 50f * direction);

        //speed limit
        if (speed < maxSpeed)
        {
            float targetForce = throttle * maxMotorForce;
            currentMotorForce = Mathf.Lerp(currentMotorForce, targetForce, Time.deltaTime * acceleration);
        }
        else
        {
            currentMotorForce = 0;
        }

        foreach (WheelCollider wheel in wheels)
        {
            wheel.motorTorque = currentMotorForce;
        }

        // breaking
        if (Input.GetKey(KeyCode.Space))
        {
            SetBrakes(brakeForce);
        }
        else
        if(Mathf.Abs(throttle) > 0.1)
            SetBrakes(0);
        else SetBrakes(brakeForce / 15f); 
    }

    private void trailerRotation()
    {
        float speedFactor = Mathf.Abs(direction);
        float reverseMultiplier = 0.1f;

        Quaternion targetRotation = trailer.rotation;
        float angle = Vector3.SignedAngle(transform.forward, trailer.forward, Vector3.up);

        

        if (direction > 0)
        {
            targetRotation = transform.rotation;
        }
        else
        {
            if (Mathf.Abs(angle) > 5f)
            {
                Vector3 reversedForward = -transform.forward;
                targetRotation = Quaternion.LookRotation(reversedForward, Vector3.up);

                speedFactor *= reverseMultiplier;
            }
        }

        trailer.rotation = Quaternion.Slerp(
            trailer.rotation,
            targetRotation,
            trailerDelay * Time.deltaTime * speedFactor 
        );
    }
    private void wheelsSpeed(float speed)
    {
        foreach (Transform wheel in WheelTransform)
        {
            wheel.Rotate(speed * Time.deltaTime, 0f, 0f);
        }
    }

    private void HandleSteering(float steer)
    {
        wheels[0].steerAngle = steer * steerAngle;
        wheels[1].steerAngle = steer * steerAngle;
    }

    private void SetBrakes(float force)
    {
        foreach (WheelCollider wheel in wheels)
        {
            wheel.brakeTorque = force;
        }
    }

    private void SpeedLimitController()
    {
        if (speed > speedLimit)
        {
            if (!speedCheck)
            {
                SpeedPenalty();
                speedCheck = true;
            }
        }
        else speedCheck = false;

    }

     void OnTriggerExit(Collider other)
    {

        if (other.CompareTag("border")) 
           LeftAreaPenalty();

    }

    private void LeftAreaPenalty()
    {
        eventClass newEvent = new eventClass();
        newEvent.type = "LeftAllowedArea";
        newEvent.severity = "Warning";
        newEvent.penalty = -20;
        newEvent.description = "You left allowed area";
        newEvent.position = transform.position;
        rating.accidents.Add(newEvent);
        Debug.Log(newEvent.severity + " : " + newEvent.description + " in position " + newEvent.position + " at " + newEvent.timestamp.ToString());
    }

    private void SpeedPenalty()
    {
        eventClass newEvent = new eventClass();
        newEvent.type = "SpeedLimitExceeded ";
        newEvent.severity = "Warning";
        newEvent.penalty = -15;
        newEvent.description = "You exceeded the speed limit";
        newEvent.position = transform.position;
        rating.accidents.Add(newEvent);
        Debug.Log(newEvent.severity + " : " + newEvent.description + " in position " + newEvent.position + " at " + newEvent.timestamp.ToString());
    }
}