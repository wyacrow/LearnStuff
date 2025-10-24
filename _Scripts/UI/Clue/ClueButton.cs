using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;


public class ClueButton : MonoBehaviour
{
    public Button button;
    public Image image;
    [SerializeField]
    private Color targetColor;
    private ClueButtonArgs args;
    public void Init()
    {
        button = GetComponent<Button>();
        image = GetComponent<Image>();
        args = new ClueButtonArgs("clueButton", targetColor);
        button.onClick.AddListener(CallColorChange);
    }
    public void OnEnable()
    {
        EventManager.Instance.AddListener<ClueButtonArgs>("clueButton", ChangeColor);
    }
    public void OnDisable()
    {
        EventManager.Instance.RemoveListener<ClueButtonArgs>("clueButton", ChangeColor);
    }
    private void CallColorChange()
{
        EventManager.Instance.TriggerEvent(args);
    }
    public void ChangeColor(ClueButtonArgs args)
    {
        image.color = args.targetColor;
    }

}