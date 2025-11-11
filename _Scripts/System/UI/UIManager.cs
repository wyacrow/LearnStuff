using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class UIManager : Singleton<UIManager>
{
    public Dictionary<string, string> pathDict;
    public Dictionary<string, GameObject> prefabDict;
    public Dictionary<string, UIPanel> panelDict;
    [SerializeField, Header("UI配置")]
    private UIConfig uIConfig;
    private Transform UIRoot
    {
        get => transform;
    }
    private string UIPath = "UI/Prefabs/";
    protected override void Awake()
    {
        base.Awake();
        pathDict = new Dictionary<string, string>() { };
        prefabDict = new Dictionary<string, GameObject>();
        panelDict = new Dictionary<string, UIPanel>();
        foreach (var item in uIConfig.UIConfigPanels)
        {
            pathDict.Add(item.name, item.path);
            prefabDict.Add(item.name, item.prefab);
        }
    }

    void Start()
    {
        OpenPanel("UIMain");
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.P))
        {
            UIPanel panel = null;
            if (panelDict.TryGetValue("UIInventory", out panel))
            {
                if (panel.isvisible)
                {
                    ClosePanel("UIInventory");
                }
                else
                {
                    OpenPanel("UIInventory");
                }
            }
            else
            {
                OpenPanel("UIInventory");
            }
        }
    }
    protected override void OnDestroy()
    {
        base.OnDestroy();
    }

    public UIPanel OpenPanel(string name)
    {
        UIPanel panel = null;
        // // 判断界面是否已打开
        // if (panelDict.TryGetValue(name, out panel))
        // {
        //     Debug.LogWarning("界面已打开： " + name);
        //     return null;
        // }

        // 获取界面路径，判断是否配置了路径
        string path = "";
        if (!pathDict.TryGetValue(name, out path))
        {
            Debug.LogWarning("界面不存在，或者路径错误： " + name);
            return null;
        }

        // 获取界面预设，判断是否已加载
        GameObject panelPrefab = null;
        if (!prefabDict.TryGetValue(name, out panelPrefab))
        {
            string prefabPath = UIPath + path;
            panelPrefab = Resources.Load<GameObject>(prefabPath);
            prefabDict.Add(name, panelPrefab);
        }

        // 打开界面  
        GameObject panelObj = Instantiate(panelPrefab, UIRoot, false);
        panel = panelObj.GetComponent<UIPanel>();
        if (!panelDict.ContainsKey(name))
        {
            panelDict.Add(name, panel);
        }
        else
        {
            panelDict[name] = panel;
        }
        panel.OnShow();
        return panel;
    }

    public bool ClosePanel(string name)
    {
        UIPanel panel = null;
        if (!panelDict.TryGetValue(name, out panel))
        {
            Debug.LogWarning("界面未打开： " + name);
            return false;
        }
        panel.OnHide();
        panel.gameObject.SetActive(false);
        return true;
    }
}