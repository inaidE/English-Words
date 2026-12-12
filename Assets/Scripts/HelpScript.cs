using UnityEngine;
using UnityEngine.UI;

public class HelpScript : MonoBehaviour
{
    public Dropdown dropdown;
    public ScrollRect scrollView;

    const string PrefKey = "HelpSection";

    readonly string[] sections =
    {
        "General",
        "Learn",
        "Control",
        "Results",
        "Settings",
        "Hotkeys"
    };

    Text helpText;

    void Start()
    {
        helpText = GetComponent<Text>();

        int index = Mathf.Clamp(PlayerPrefs.GetInt(PrefKey, 0), 0, sections.Length - 1);

        dropdown.value = index;
        dropdown.onValueChanged.AddListener(ShowSection);

        ShowSection(index);
    }

    void ShowSection(int index)
    {
        var resource = Resources.Load<TextAsset>(
            $"HelpSections/{sections[index]}");

        helpText.text = resource.text;

        Canvas.ForceUpdateCanvases();
        LayoutRebuilder.ForceRebuildLayoutImmediate(scrollView.content);

        scrollView.StopMovement();
        scrollView.content.anchoredPosition = Vector2.zero;
        scrollView.verticalNormalizedPosition = 1;

        PlayerPrefs.SetInt(PrefKey, index);
        PlayerPrefs.Save();
    }

    void Update()
    {
        if (Input.inputString.Length > 0)
        {
            int index = Input.inputString[0] - '1';

            if (index >= 0 && index < sections.Length)
            {
                dropdown.Hide();
                dropdown.value = index;
            }
        }
    }
}