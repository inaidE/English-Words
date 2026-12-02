using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class WordsScript : MonoBehaviour
{
    public DataScript data;
    public Button mainButton;

    AudioSource audioSource;

    void Start()
    {
        audioSource = GetComponent<AudioSource>();

        var hText = GameObject.Find("HText")?.GetComponent<Text>();
        if (hText != null)
            hText.text = data.CurrentTopicName;

        var words = data.GetCurrentWords();
        foreach (var w in words)
        {
            string eng = w[0];
            string soundPath = w[1].Replace('\\', '/');
            string rus = w[2];

            var b = Instantiate(mainButton);
            b.GetComponentInChildren<Text>().text = $"{eng} — {rus}";
            b.transform.SetParent(transform);
            b.transform.localScale = Vector2.one;

            b.onClick.AddListener(() => PlaySound(soundPath));
        }

        var es = GameObject.Find("EventSystem").GetComponent<EventSystem>();
        if (transform.childCount > 0)
            es.SetSelectedGameObject(transform.GetChild(0).gameObject);
    }

    void PlaySound(string path)
    {
        var clip = Resources.Load<AudioClip>("Sounds/" + path);
        if (clip != null)
        {
            audioSource.Stop();
            audioSource.PlayOneShot(clip);
        }
    }
}