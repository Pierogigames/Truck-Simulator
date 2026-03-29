using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class trafficPoint : MonoBehaviour
{
    public GameObject[] connections;

    void Awake()
    {
        GetComponent<MeshRenderer>().enabled = false;
    }

    void OnDrawGizmos()
    {

            Gizmos.color = Color.red;

            for (int i = 0; i < connections.Length; i++)
            {
                    Gizmos.DrawLine(transform.position, connections[i].transform.position);

            }

    }

}
