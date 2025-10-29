using System;
using System.Collections.Generic;
using UnityEngine;

namespace Utils
{
    /// <summary>
    /// Timer对象池管理类，用于管理Timer实例
    /// </summary>
    public class TimerManager : Singleton<TimerManager>
    {
        private Queue<Timer> timerPool = new Queue<Timer>();
        private List<Timer> activeTimers = new List<Timer>();

        protected override void Awake()
        {
            base.Awake();
            DontDestroyOnLoad(gameObject);
        }

        private Timer GetTimer(string name)
        {
            Timer timer;
            if (timerPool.Count > 0)
            {
                timer = timerPool.Dequeue();
            }
            else
            {
                GameObject timerGO = new GameObject(name + " Timer");
                timerGO.transform.SetParent(transform);
                timer = timerGO.AddComponent<Timer>();
            }

            activeTimers.Add(timer);
            return timer;
        }

        private void ReturnTimer(Timer timer)
        {
            if (activeTimers.Contains(timer))
            {
                activeTimers.Remove(timer);
                timer.ResetTimer();
                timer.gameObject.SetActive(false);
                timerPool.Enqueue(timer);
            }
        }

        private void ReturnTimer(string name)
        {
            Timer timer = activeTimers.Find(t => t != null && t.timerID == name);
            if (timer != null)
                ReturnTimer(timer);
        }

        public Timer StartTimer(float duration, Action callback, string name)
        {
            Timer timer = GetTimer(name);
            timer.gameObject.SetActive(true);
            timer.Initialize(duration, callback, false, () => ReturnTimer(timer), name);
            return timer;
        }

        public Timer StartLoopTimer(float interval, Action callback, string name)
        {
            Timer timer = GetTimer(name);
            timer.gameObject.SetActive(true);
            timer.Initialize(interval, callback, true, () => ReturnTimer(timer), name);
            return timer;
        }

        public void StopTimer(Timer timer)
        {
            if (timer != null && activeTimers.Contains(timer))
            {
                timer.StopTimer();
                ReturnTimer(timer);
            }
        }

        public void ClearAllTimers()
        {
            foreach (var timer in new List<Timer>(activeTimers))
            {
                StopTimer(timer);
            }
        }

        protected override void OnDestroy()
        {
            ClearAllTimers();
        }
    }
    
}