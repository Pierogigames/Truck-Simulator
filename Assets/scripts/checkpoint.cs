using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class checkpoint : MonoBehaviour
{
    public int id;
    public checkpointSystem checkpointSys;
    
    void OnTriggerEnter(Collider other)
    {
        if(other.transform.tag == "truck")
        checkpointSys.ChangeChecpoint(id);
    }


}
