using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class menu : MonoBehaviour
{
    [SerializeField] private scenario scenario;
    [SerializeField] private GameObject buttonTemplate;
    [Header("PreviewTextAndIcons")]
    [SerializeField] private Text title;
    [SerializeField] private Text description;
    [SerializeField] private Text vechicle;
    [SerializeField] private Text timeLimit;
    [SerializeField] private Text speedLimit;
    [SerializeField] private Image cover;
    [SerializeField] private spriteSwitcher rain;
    [SerializeField] private spriteSwitcher traffic;
    [SerializeField] private spriteSwitcher day;

    public void ExitGame()
    {
        Application.Quit();
    }

    public void ResetData()
    {
        ScenarioClass data = scenario.scenarios[scenario.activeScenario];
        title.text = data.name;
        description.text = data.description;
        vechicle.text = data.vechicle.transform.name;
        timeLimit.text = data.TimeLimit / 60 + " min";
        speedLimit.text = "maksymalna prêdkoœæ " + data.SpeedLimit + "km/h".ToString();
        rain.SetState(data.rain);
        day.SetState(data.day);
        traffic.SetState(data.traffic);

        if (data.cover != null)
            cover.sprite = data.cover;
    }

    void Start()
    {
        for (int i = 1; i < scenario.scenarios.Count; i++)
        {

            int index = i;
            GameObject newButton = Instantiate(
                buttonTemplate,
                buttonTemplate.transform.parent
            );

            RectTransform rt = newButton.GetComponent<RectTransform>();
            RectTransform baseRT = buttonTemplate.GetComponent<RectTransform>();

            rt.anchoredPosition = baseRT.anchoredPosition + new Vector2(0f, -17);

            buttonTemplate = newButton;

            Button buttonScript = newButton.GetComponent<Button>();
            buttonScript.onClick.RemoveAllListeners();

            Text txt = newButton.GetComponentInChildren<Text>();
            txt.text = scenario.scenarios[i].name;

            buttonScript.onClick.AddListener(() =>
            {
                scenario.SetActiveScenario(index);
                ResetData();
            });
        }
        ResetData();
    }

}
