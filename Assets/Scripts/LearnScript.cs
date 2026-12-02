using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;

public class LearnScript : MonoBehaviour
{
    public DataScript data;
    public Button mainButton;

    void Start()
    {
        var dropdown = GameObject.Find("MainDropdown").GetComponent<Dropdown>();
        dropdown.value = data.Level;
        dropdown.onValueChanged.AddListener(OnValueChangeHandler);

        for (int i = 0; i < data.TopicCount; i++)
        {
            int index = i;
            var b = Instantiate(mainButton);
            b.GetComponentInChildren<Text>().text = data.Topic(i);
            b.transform.SetParent(transform);
            b.transform.localScale = Vector2.one;
            b.onClick.AddListener(() =>
            {
                data.SetTopic(index);
                SceneManager.LoadScene(6);
            });
        }

        var es = GameObject.Find("EventSystem").GetComponent<EventSystem>();
        if (transform.childCount > 0)
        {
            es.SetSelectedGameObject(transform.GetChild(0).gameObject);
        }
    }

    void OnValueChangeHandler(int i)
    {
        if (i != data.Level)
        {
            data.SetLevel(i);
            SceneManager.LoadScene(1);
        }
    }
}