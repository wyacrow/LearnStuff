using System;
using UnityEngine;

namespace Utils{
    /// <summary>
    /// 具体的Unity计时器类
    /// </summary>
    public class Timer: MonoBehaviour 
    {
        public String timerID;
        private float duration;
        private Action callback;
        private bool isLoop;
        private Action onCompleted;
        private bool isRunning = false;

        /// <summary>
        /// 初始化计时器
        /// </summary>
        /// <param name="duration">持续时间</param>
        /// <param name="callback">回调函数</param>
        /// <param name="isLoop">是否循环</param>
        /// <param name="onCompleted">完成时的回调</param>
        public void Initialize(float duration, Action callback, bool isLoop, Action onCompleted, string timerID)
        {
            this.duration = duration;
            this.callback = callback;
            this.isLoop = isLoop;
            this.onCompleted = onCompleted;
            this.isRunning = true;
            this.timerID = timerID;
            
            StartCoroutine(TimerCoroutine());
        }

        /// <summary>
        /// 计时器协程
        /// </summary>
        private System.Collections.IEnumerator TimerCoroutine()
        {
            while (isRunning)
            {
                yield return new WaitForSeconds(duration);
                
                if (!isRunning) break;
                
                // 执行回调
                callback?.Invoke();
                
                // 如果不是循环计时器则完成
                if (!isLoop)
                {
                    isRunning = false;
                    onCompleted?.Invoke();
                    break;
                }
            }
        }

        /// <summary>
        /// 停止计时器
        /// </summary>
        public void StopTimer()
        {
            isRunning = false;
        }

        /// <summary>
        /// 重置计时器状态
        /// </summary>
        public void ResetTimer()
        {
            StopAllCoroutines();
            isRunning = false;
            duration = 0f;
            callback = null;
            isLoop = false;
            onCompleted = null;
        }

        /// <summary>
        /// 检查计时器是否正在运行
        /// </summary>
        /// <returns>运行状态</returns>
        public bool IsRunning()
        {
            return isRunning;
        }

    }

}
