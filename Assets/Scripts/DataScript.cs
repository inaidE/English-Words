using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

[System.Serializable]
public struct WordInfo
{
    public string En;
    public string Au;
    public string Ru;

    public WordInfo(string[] w)
    {
        En = w[0];
        Au = w[1];
        Ru = w[2];
    }
}

[CreateAssetMenu(fileName = "GameData", menuName = "Game Data", order = 51)]
public class DataScript : ScriptableObject
{
    [SerializeField] int level;

    [SerializeField] List<string> data;
    [SerializeField] List<string> topics;
    [SerializeField] List<WordInfo> words = new List<WordInfo>();

    [SerializeField] int[] itemIndex = new int[4];

    [SerializeField] float[] scrollbarValue = new float[4] { 1, 1, 1, 1 };

    public int S1ItemIndex
    {
        get => itemIndex[level];
        set => itemIndex[level] = value;
    }

    public float S1ScrollbarValue
    {
        get => scrollbarValue[level];
        set => scrollbarValue[level] = value;
    }

    void Awake()
    {
        data = new List<string>(Resources.LoadAll<TextAsset>("Data")
            .Select(e => e.name));

        SetLevel(level);
    }

    void Reset() => Awake();

    public int Level { get => level; }

    public void SetLevel(int newLevel)
    {
        level = newLevel;

        topics = new List<string>(data
            .Where(e => e.StartsWith((newLevel + 1) + ".")));
    }

    public int TopicCount { get => topics.Count; }

    public string Topic(int i) => topics[i].Remove(0, 2);

    public void GetWords(int topicIndex, bool reset = true)
    {
        if (reset)
            words.Clear();

        string text = Resources.Load<TextAsset>(
            "Data/" + topics[topicIndex]).text;

        foreach (var str in text.Split('\n'))
        {
            string[] w = str.TrimEnd('\r').Split('#');

            if (w.Length == 3)
                words.Add(new WordInfo(w));
        }
    }

    public int WordCount { get => words.Count; }

    public string Word(int i) =>
        $"{words[i].En}     \u2013   {words[i].Ru}";

    public void PlayAudio(int wordIndex)
    {
        var audio = Camera.main.GetComponent<AudioSource>();

        audio.clip = Resources.Load<AudioClip>(
            "Sounds/" + words[wordIndex].Au.Replace('\\', '/'));

        audio.Play();
    }

    public void SetNavigationDown(Selectable from, Selectable to)
    {
        var nav = from.navigation;
        nav.selectOnDown = to;
        from.navigation = nav;
    }
}
