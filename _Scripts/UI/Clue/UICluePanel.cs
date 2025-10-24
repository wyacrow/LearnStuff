using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ClueButtonArgs : GameEventArgs
{
    public ClueButton[] childButtons;
    public Color targetColor;
    public ClueButtonArgs(string name, Color color) : base(name)
    {
        targetColor = color;
    }
}
public class UICluePanel : UIPanel
{
    public ClueButton[] btns;
    public ClueButtonArgs args;
    void Awake()
    {
        Color newColor = Color.green;
        args = new ClueButtonArgs("CallButton", newColor);
    }

    public override void OnShow()
    {
        base.OnShow();
        btns = GetComponentsInChildren<ClueButton>();
        foreach (var btn in btns)
        {
            btn.Init();
        }
    }
}
