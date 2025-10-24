using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
[CreateAssetMenu(fileName = "UIConfig", menuName = "UI")]
public class UIConfig : ScriptableObject
{
    [Serializable]
    public class PanelConfig
    {
        public string name;
        public string path;
        public GameObject prefab;
    }
    public List<PanelConfig> UIConfigPanels = new();
}