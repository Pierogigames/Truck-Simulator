using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class parkingSpot : MonoBehaviour
{
    private Transform trailer;
    private ratingSystem rating;
    private bool check = true;

    void Start()
    {
        trailer = GameObject.FindGameObjectWithTag("trailer").transform;
        rating = GameObject.FindGameObjectWithTag("rating").GetComponent<ratingSystem>();
    }


    void Update()
    {

        float angle = Vector3.SignedAngle(transform.forward, trailer.transform.forward, Vector3.up);

        if (Vector3.Distance(transform.position, trailer.transform.position) < 3f && angle < 7f && check)
        {
            rating.ShowSummary();
            check = false;
        }

    }
}
