using UnityEngine;
using UnityEditor;
using System.Collections.Generic;

public class checkpointSystem : MonoBehaviour
{

    public GameObject prefab;
    public GameObject lastCheckpoint;
    public GameObject startSpot;
    public List<GameObject> checkpoints = new List<GameObject>();

    void Start()
    {
        for (int i = 0; i < checkpoints.Count ; i++)
        {
            checkpoint checkpointData = checkpoints[i].GetComponent<checkpoint>();
            checkpointData.id = i;
            checkpointData.checkpointSys = this;
            checkpoints[i].SetActive(false);
        }
        checkpoints[0].SetActive(true);
        checkpoints.Add(lastCheckpoint);
        lastCheckpoint.SetActive(false);
        startSpot.SetActive(false);
    }

    public void ChangeChecpoint(int i)
    {
        checkpoints[i].SetActive(false);
        checkpoints[i + 1].SetActive(true);
    }

    void OnDrawGizmos()
    {
        if (checkpoints.Count > 2)
        {
            Gizmos.color = Color.green;
            for (int i = 0; i < checkpoints.Count - 1; i++)
            {
                if (checkpoints[i + 1] != null)
                    Gizmos.DrawLine(checkpoints[i].transform.position, checkpoints[i + 1].transform.position);

            }
        }
    }
}

