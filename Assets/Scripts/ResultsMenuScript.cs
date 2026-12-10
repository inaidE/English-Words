using UnityEngine;
using UnityEngine.UI;

public class ResultsMenuScript : MenuScript
{
    public Canvas dialogCanvas;

    DialogScript dialog;
    ResultsScript resultsScript;

    protected new void Start()
    {
        InitMenu(new string[]
        {
            "Удалить первый результат",
            "Удалить все результаты"
        }, MenuHandler);

        dialog = dialogCanvas.GetComponent<DialogScript>();

        resultsScript =
            mainCanvas.GetComponentInChildren<ResultsScript>();

        if (resultsScript.data.ResultCount == 0)
        {
            DisableMenuItem(0);
            DisableMenuItem(1);
        }

        base.Start();
    }

    void DisableAll()
    {
        UpdateHeaderNavigation(null);

        es.SetSelectedGameObject(GameObject.Find("HLButton"));

        DisableMenuItem(0);
        DisableMenuItem(1);
    }

    void UpdateHeaderNavigation(Button firstResult)
    {
        resultsScript.data.SetNavigationDown(
            GameObject.Find("HLButton").GetComponent<Button>(),
            firstResult);

        resultsScript.data.SetNavigationDown(
            GameObject.Find("HRButton").GetComponent<Button>(),
            firstResult);
    }

    void MenuHandler(int n)
    {
        if (n == 0)
        {
            var content = GameObject.Find("Content").transform;

            if (content.childCount > 0)
                Destroy(content.GetChild(0).gameObject);

            if (content.childCount > 1)
            {
                var next = content.GetChild(1)
                    .GetComponent<Button>();

                UpdateHeaderNavigation(next);

                es.SetSelectedGameObject(next.gameObject);
            }
            else
                DisableAll();
        }
        else if (n == 1)
        {
            dialog.ShowDialog(
                "Подтверждение",
                "Удалить всю информацию\nо результатах тестирования?",
                new string[] { "Да", "Нет" },
                DeleteAllHandler,
                1,
                1);
        }
    }

    void DeleteAllHandler(int n)
    {
        if (n == 1)
            return;

        var content = GameObject.Find("Content").transform;

        for (int i = 0; i < content.childCount; i++)
            Destroy(content.GetChild(i).gameObject);

        DisableAll();
    }
}
