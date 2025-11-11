using System.Collections;
using System.Collections.Generic;
using UnityEditor.UI;
using UnityEngine;
using UnityEngine.Rendering;

public class UIPanel : MonoBehaviour, IPanel
{
    protected Dictionary<string, UIPanel> m_panels;
    public bool isvisible = false;
    public virtual void OnShow()
    {
        isvisible = true;
    }

    public virtual void OnHide()
    {
        isvisible = false;
    }

    public virtual void Init()
    {

    }

    public virtual void Close()
    {
        isvisible = false;
        gameObject.SetActive(false);
    }

    public void OpenChildPanel(string name)
    {
        UIPanel panel = UIManager.Instance.OpenPanel(name);
        if (panel != null)
        {
            if (m_panels == null)
                m_panels = new Dictionary<string, UIPanel>();
            
            if (!m_panels.ContainsKey(name))
            {
                m_panels.Add(name, panel);
            }
            else
            {
                panel.OnShow();
            }
        }  
    }

    public void OpenPanel(string name)
    {
        UIManager.Instance.OpenPanel(name);
    }
    
    protected void CloseChildPanel(string name)
    {
        UIPanel childPanel = null;
        if (!m_panels.TryGetValue(name, out childPanel))
        {
            Debug.LogWarning("子页面" + name + "不存在");
            return;
        }
        childPanel.Close();            
    }
}