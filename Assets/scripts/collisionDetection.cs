using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class collisionDetection : MonoBehaviour
{

    [SerializeField] private float cooldown;

    private ratingSystem rating;
    private float cTime; // cooldown Timer


    void OnCollisionEnter(Collision other)
    {
        if(cTime < 0 && !other.transform.CompareTag("truck"))
        {
            eventClass newEvent = new eventClass();

            if(other.transform.CompareTag("car"))
            {
                newEvent.type = "CollisionWithVehicle";
                newEvent.severity = "Critical";
                newEvent.penalty = -50;
                newEvent.description = "You hit the car";
                newEvent.position = transform.position;
                rating.accidents.Add(newEvent);
                Debug.Log(newEvent.severity + " : " + newEvent.description + " in position " + newEvent.position + " at " + newEvent.timestamp.ToString());
            }
            else
            {
                newEvent.type = "CollisionWithObstacle";
                newEvent.severity = "Warning";
                newEvent.penalty = -30;
                newEvent.description = "You hit the " + other.transform.name;
                newEvent.position = transform.position;
                rating.accidents.Add(newEvent);
                Debug.Log(newEvent.severity + " : " + newEvent.description + " in position " + newEvent.position + " at " + newEvent.timestamp.ToString());
            }
             cTime = cooldown;
        }

    }
    void Update()
    {
        cTime -= Time.deltaTime;
    }
    void Start()
    {
        rating = GameObject.FindGameObjectWithTag("rating").GetComponent<ratingSystem>();
    }

}
