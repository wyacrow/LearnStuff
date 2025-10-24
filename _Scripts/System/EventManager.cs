using System;
using System.Collections.Generic;
using UnityEngine;

// 自定义事件参数基类
public class GameEventArgs : EventArgs
{
    public string EventName { get; set; }
    public GameEventArgs(string name)
    {
        EventName = name;
    }
}

public class EventManager : Singleton<EventManager>
{

    // 存储事件的字典
    private Dictionary<string, Delegate> eventDictionary = new Dictionary<string, Delegate>();

    // 注册事件监听器
    public void AddListener<T>(string eventName, Action<T> listener) where T : GameEventArgs
    {
        if (eventDictionary.ContainsKey(eventName))
        {
            eventDictionary[eventName] = (Action<T>)eventDictionary[eventName] + listener;
        }
        else
        {
            eventDictionary.Add(eventName, listener);
        }
    }

    // 移除事件监听器
    public void RemoveListener<T>(string eventName, Action<T> listener) where T : GameEventArgs
    {
        if (eventDictionary.ContainsKey(eventName))
        {
            eventDictionary[eventName] = (Action<T>)eventDictionary[eventName] - listener;
        }
    }

    // 触发事件
    public void TriggerEvent<T>(T eventArgs) where T : GameEventArgs
    {
        if (eventDictionary.ContainsKey(eventArgs.EventName))
        {
            var action = eventDictionary[eventArgs.EventName] as Action<T>;
            action?.Invoke(eventArgs);
        }
    }
}