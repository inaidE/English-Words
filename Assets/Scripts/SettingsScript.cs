using UnityEngine;
using UnityEngine.UI;

public class SettingsScript : MonoBehaviour
{
    public DataScript data;

    void Start()
    {
        var toggle = GameObject.Find("1Toggle")
            .GetComponent<Toggle>();

        toggle.isOn = data.OptAudioEnRu;
        toggle.onValueChanged.AddListener(
            b => data.OptAudioEnRu = b);

        var dropdown = GameObject.Find("2Dropdown")
            .GetComponent<Dropdown>();

        dropdown.value = data.OptTopicName;
        dropdown.onValueChanged.AddListener(
            v => data.OptTopicName = v);
    }
}
