using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;

[CreateAssetMenu(fileName = "GameData", menuName = "Game Data", order = 51)]
public class DataScript : ScriptableObject
{
    [SerializeField] int level;
    [SerializeField] int topicIndex;
    [SerializeField] List<string> data;
    [SerializeField] List<string> topics;

    void Awake()
    {
        data = new List<string>(Resources.LoadAll<TextAsset>("Data")
            .Select(e => e.name));
        SetLevel(level);
    }

    void Reset() => Awake();

    public int Level { get => level; }
    public int TopicIndex { get => topicIndex; }

    public void SetLevel(int newLevel)
    {
        level = newLevel;
        topics = new List<string>(data
            .Where(e => e.StartsWith((newLevel + 1) + ".")));
    }

    public void SetTopic(int index)
    {
        topicIndex = index;
    }

    public int TopicCount { get => topics.Count; }
    public string Topic(int i) => topics[i].Remove(0, 2);
    public string CurrentTopicName => Topic(topicIndex);

    public List<string[]> GetCurrentWords()
    {
        var result = new List<string[]>();
        var asset = Resources.Load<TextAsset>("Data/" + topics[topicIndex]);
        if (asset == null) return result;

        var lines = asset.text.Split(new[] { '\r', '\n' }, System.StringSplitOptions.RemoveEmptyEntries);
        foreach (var line in lines)
        {
            var parts = line.Split('#');
            if (parts.Length >= 3)
                result.Add(parts);
        }
        return result;
    }
}