using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;


public class ratingSystem : MonoBehaviour
{
    public List<eventClass> accidents = new List<eventClass>();

    [SerializeField] scenario scenario;

    [Header("previewText")]
    [SerializeField] Text id;
    [SerializeField] Text type;
    [SerializeField] Text timestamp;
    [SerializeField] Text severity;
    [SerializeField] Text penalty;
    [SerializeField] Text position;
    [SerializeField] Text basicData;
    [SerializeField] Text statusText;
    [SerializeField] Text sessionId;
    [SerializeField] Canvas canvas;

    private int points = 100;
    private bool status = true;


    public void ShowSummary()
    {
        canvas.enabled = true;
        Time.timeScale = 0;
        Cursor.lockState = CursorLockMode.None;
        ShowErrors();
        SetBasicDataText();


    }
    private void SetBasicDataText()
    {

        ScenarioClass data = scenario.scenarios[scenario.activeScenario];

        string text = string.Join("\n", new string[]
        {
            System.DateTime.Now.ToString("dd:MM:yy"),
            scenario.StartTime,
            System.DateTime.Now.ToString("HH:mm:ss"),
            (data.TimeLimit - scenario.timeLimit) + "s".ToString(),
            data.name,
            data.vechicle.transform.name,
            data.day ? "dzieñ" : "noc",
            TakNie(data.rain),
            TakNie(data.traffic),
            points.ToString()
        });

        basicData.text = text;
        if (points < 0)
            status = false;

        statusText.text = status ? "zaliczone" : "niezaliczone".ToString();

        if (!PlayerPrefs.HasKey("sessionId"))
        {
            PlayerPrefs.SetInt("sessionId", 0);
        }

        PlayerPrefs.SetInt("sessionId", PlayerPrefs.GetInt("sessionId") + 1);
        PlayerPrefs.Save();
        sessionId.text = "Sesja: " + PlayerPrefs.GetInt("sessionId").ToString();

    }
    private string TakNie(bool input)
    {
        if (input)
            return "tak";
        else
            return "nie";
    }

    private void ShowErrors()
    {
        for (int i = 0; i < accidents.Count; i++)
        {
            points += accidents[i].penalty;

            if (accidents[i].severity == "Critical")
                status = false;

            id.text += (i + 1) + "\n".ToString();
            type.text += accidents[i].type + "\n";
            timestamp.text += accidents[i].timestamp + "\n";
            severity.text += accidents[i].severity + "\n";
            penalty.text += accidents[i].penalty + "\n".ToString();

            //position
            string x = Mathf.RoundToInt(accidents[i].position.x).ToString();
            string y = Mathf.RoundToInt(accidents[i].position.y).ToString();
            string z = Mathf.RoundToInt(accidents[i].position.z).ToString();
            position.text += x + ","+ y + "," + z  + "\n";
        }
    }

    public void GoToMenu()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

}
