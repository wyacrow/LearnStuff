using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UIElements;
public class DebugInfoSet : MonoBehaviour
{
    public TextMeshProUGUI myText;
    public void SetText(TextMeshProUGUI text)
    {
        myText = text;
        RectTransform rect = GetComponent<RectTransform>();
        rect.sizeDelta = new Vector2(400, rect.sizeDelta.y);
        text.color = Color.black;
        text.fontSize = 24;
        text.alignment = TextAlignmentOptions.Left;
    }
    public void UpdateText(string text)
    {
        myText.text = text;
    }
}
public class DebuggerUI : MonoBehaviour
{
    public Transform UIParent;
    public static DebuggerUI Instance;
    public static Dictionary<string, DebugInfoSet> debugInfoSets = new Dictionary<string, DebugInfoSet>();
    void Awake()
    {
        Instance = this;
    }
    public void UpdateDebugLine(string name, string info)
    {
        if (debugInfoSets.ContainsKey(name))
        {
            debugInfoSets[name].UpdateText(info);
        }
        else
        {
            GameObject newLine = new GameObject(name);
            TextMeshProUGUI text = newLine.AddComponent<TextMeshProUGUI>();
            DebugInfoSet set = newLine.AddComponent<DebugInfoSet>();
            set.SetText(text);
            newLine.transform.SetParent(UIParent);
            debugInfoSets.Add(name, set);
            set.UpdateText(info);
        }
    }
}
