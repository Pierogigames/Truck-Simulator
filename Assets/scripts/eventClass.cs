using UnityEngine;

public class eventClass 
{
    public string type;
    public string timestamp;
    public string severity;
    public int penalty;
    public string description;
    public Vector3 position;



    public eventClass()
    {
        timestamp = System.DateTime.Now.ToString("HH:mm:ss");

    } 
}
