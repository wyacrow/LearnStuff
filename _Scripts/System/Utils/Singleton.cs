using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Singleton<T> : MonoBehaviour where T : Singleton<T>
{
    private static T _instance;
    
    // 用于标记是否需要在场景切换时销毁单例
    private static bool _isShuttingDown = false;
    
    public static T Instance
    {
        get
        {
            if (_isShuttingDown)
            {
                Debug.LogWarning($"[Singleton] Instance '{typeof(T)}' already destroyed. Returning null.");
                return null;
            }
            
            if (_instance == null)
            {
                // 在场景中查找已存在的实例
                _instance = FindObjectOfType<T>();
                
                if (_instance == null)
                {
                    // 创建新的GameObject并添加组件
                    GameObject singletonObject = new GameObject();
                    _instance = singletonObject.AddComponent<T>();
                    singletonObject.name = typeof(T).ToString() + " (Singleton)";
                }
                
                // 保证在场景切换时不被销毁
                DontDestroyOnLoad(_instance.gameObject);
            }
            
            return _instance;
        }
    }
    
    protected virtual void Awake()
    {
        // 确保只有一个实例存在
        if (_instance != null && _instance != this)
        {
            Destroy(gameObject);
        }
        else
        {
            _instance = (T)this;
            DontDestroyOnLoad(gameObject);
        }
    }
    
    protected virtual void OnApplicationQuit()
    {
        _isShuttingDown = true;
    }
    
    protected virtual void OnDestroy()
    {
        if (_instance == this)
        {
            _isShuttingDown = true;
        }
    }
}