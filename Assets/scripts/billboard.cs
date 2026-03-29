using UnityEngine;
using UnityEngine.UI;


public class billboard : MonoBehaviour
{
    [SerializeField] private Text txt;

    private Transform player;

    void Start()
    {
         player = GameObject.FindGameObjectWithTag("Player").transform;
    }

    void LateUpdate()
    {
        transform.forward = Camera.main.transform.forward;
        float distance = Vector3.Distance(player.position, transform.position);
        txt.text = Mathf.Round(distance).ToString() + "m";

    }
}
