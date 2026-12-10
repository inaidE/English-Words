using UnityEngine;
using UnityEngine.UI;

public class SettingsScript : MonoBehaviour
{
    public DataScript data;

    void Start()
    {
        // 1. Автоматическое воспроизведение аудио

        var toggle = GameObject.Find("1Toggle")
            .GetComponent<Toggle>();

        toggle.isOn = data.OptAudioEnRu;
        toggle.onValueChanged.AddListener(
            b => data.OptAudioEnRu = b);

        var button4 = GameObject.Find("4Button")
            .GetComponent<Button>();

        var button4Text = button4.GetComponentInChildren<Text>();

        // 2. Язык названий тем

        var dropdown = GameObject.Find("2Dropdown")
            .GetComponent<Dropdown>();

        dropdown.value = data.OptTopicName;

        dropdown.onValueChanged.AddListener(v =>
        {
            data.OptTopicName = v;
            button4Text.text = data.Topic(0);
        });

        // 3. Уровень громкости

        data.GetWords(0);

        var text3 = GameObject.Find("3Text")
            .GetComponent<Text>();

        var slider = GameObject.Find("3Slider")
            .GetComponent<Slider>();

        slider.value = data.OptVolume;
        text3.text = $"  Уровень громкости ({data.OptVolume}):";

        slider.onValueChanged.AddListener(v =>
        {
            data.OptVolume = (int)v;
            text3.text = $"  Уровень громкости ({(int)v}):";
        });

        GameObject.Find("3Button").GetComponent<Button>()
            .onClick.AddListener(() =>
            {
                button4Text.text = data.Word(0);
                data.PlayAudio(0);
            });

        // 4. Размер шрифта и высота кнопок

        var text4 = GameObject.Find("4Text")
            .GetComponent<Text>();

        slider = GameObject.Find("4Slider1")
            .GetComponent<Slider>();

        slider.value = data.OptMainButtonFontSize;
        button4Text.fontSize = data.OptMainButtonFontSize;

        slider.onValueChanged.AddListener(v =>
        {
            data.OptMainButtonFontSize = (int)v;
            button4Text.fontSize = (int)v;
            text4.text = Opt4Comment();
        });

        slider = GameObject.Find("4Slider2")
            .GetComponent<Slider>();

        slider.value = data.OptMainButtonHeight;
        data.SetHeight(button4, data.OptMainButtonHeight);

        slider.onValueChanged.AddListener(v =>
        {
            data.OptMainButtonHeight = (int)v;
            data.SetHeight(button4, (int)v);
            text4.text = Opt4Comment();
        });

        text4.text = Opt4Comment();

        button4Text.text = data.Topic(0);

        button4.onClick.AddListener(() =>
        {
            if (button4Text.text == data.Word(0))
                button4Text.text = data.Topic(0);
            else
                button4Text.text = data.Word(0);
        });
    }

    string Opt4Comment() =>
        $"  Шрифт ({data.OptMainButtonFontSize}) и высота "
        + $"({data.OptMainButtonHeight})\n  кнопок в списках:";
}
