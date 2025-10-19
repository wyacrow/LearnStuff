using System.Collections;
using System.Collections.Generic;
using UnityEngine;


namespace Utils
{
    /// <summary>
    /// 对象池中对象的接口定义
    /// </summary>
    public interface IObject
    {
        /// <summary>
        /// 实例化对象
        /// </summary>
        GameObject Instantiate();

        /// <summary>
        /// 初始化对象（从池中取出时调用）
        /// </summary>
        void Init();

        /// <summary>
        /// 重置对象（返回池中时调用）
        /// </summary>
        void Reset();
    }
}