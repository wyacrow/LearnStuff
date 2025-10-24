using UnityEngine;
using UnityEngine.UI;

public class UIMain : UIPanel
{
    public Button clueBtn;
    void OnEnable()
    {
        clueBtn.onClick.AddListener(OpenCluePanel);
    }
    public override void OnShow()
    {
        
    }

    public override void OnHide()
    {
        
    }

    public override void Init()
    {

    }

    public override void Close()
    {
        gameObject.SetActive(false);
    }
    
    private void OpenCluePanel()
    {
        UIPanel panel = null;
        if (m_panels == null)
        {
            m_panels = new();
        }
        if (!m_panels.TryGetValue("UICluePanel", out panel))
        {
            OpenChildPanel("UICluePanel");
            return;
        }
        if (!m_panels["UICluePanel"].isvisible)
        {
            print("open");
            OpenChildPanel("UICluePanel");
        }
        else
        {
            CloseChildPanel("UICluePanel");
            
        }
    }
}