using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

[System.Serializable]
public class ScenarioClass
{
    [Header("Basic")]
    public string name;
    public string description;
    public Sprite cover;
    public int TimeLimit;
    public float SpeedLimit;
    [Header("Objects")]
    public GameObject vechicle;
    public GameObject checkpointSystem;
    public GameObject obstacle;
    public GameObject allowedArea;
    [Header("Enviroment")]
    public bool day;
    public bool rain;
    public bool traffic;

}

public class scenario : MonoBehaviour
{
    public List<ScenarioClass> scenarios = new List<ScenarioClass>();
    public int activeScenario;
    public int timeLimit = 0;
    public string StartTime;

    [SerializeField] GameObject rain;
    [SerializeField] GameObject traffic;
    [SerializeField] GameObject[] dayCycle;
    [SerializeField] Text clock;
    [SerializeField] ratingSystem ratingSystem;



    public void SetActiveScenario(int i)
    {
        activeScenario = i;
    }

    public void StartScenario()
    {
        var scenario = scenarios[activeScenario];
        Time.timeScale = 1;

        StartTime = System.DateTime.Now.ToString("HH:mm:ss");
        timeLimit = scenario.TimeLimit;
        StartCoroutine(Countdown());


        if (scenario.checkpointSystem == null)
        {
            Debug.Log("CheckpointSystem not assigned");
        }
        else
        {
            GameObject checkpoints = Instantiate(
                scenario.checkpointSystem,
                transform.position,
                transform.rotation
            );

            if (scenario.vechicle == null)
            {
                Debug.Log("Vechicle not assigned");
            }
            else
            {
                Transform startSpot = checkpoints
                    .GetComponent<checkpointSystem>()
                    .startSpot.transform;

                GameObject truck = Instantiate(
                    scenario.vechicle,
                    startSpot.position,
                    startSpot.rotation
                );

                truck.GetComponentInChildren<truckController>().speedLimit = scenario.SpeedLimit;
            }
        }

        if (scenario.obstacle == null)
        {
            Debug.Log("Obstacle not assigned");
        }
        else
        {
            Instantiate(
                scenario.obstacle,
                transform.position,
                transform.rotation
            );
        }

        if (scenario.allowedArea == null)
        {
            Debug.Log("Allowed area not assigned");
        }
        else
        {
            Instantiate(
                scenario.allowedArea,
                transform.position,
                transform.rotation
            );
        }

        traffic.SetActive(scenario.traffic);
        rain.SetActive(scenario.rain);

        dayCycle[0].SetActive(scenario.day);
        dayCycle[1].SetActive(!scenario.day);
    }

    IEnumerator Countdown()
    {


        while (timeLimit > 0)
        {
            yield return new WaitForSeconds(1f);
            timeLimit--;
            if(timeLimit % 60 > 9)
            clock.text = (timeLimit / 60) + ":" + (timeLimit % 60).ToString();
            else clock.text = (timeLimit / 60) + ":0" + (timeLimit % 60).ToString();
        }

        EndOfTime();
        ratingSystem.ShowSummary();
    }

    private void EndOfTime()
    {
        eventClass newEvent = new eventClass();

        newEvent.type = "TimeHasElapsed";
        newEvent.severity = "Critical";
        newEvent.penalty = -60;
        newEvent.description = "The time allocated for the task has elapsed";
        newEvent.position = transform.position;
        ratingSystem.accidents.Add(newEvent);
    }

}


