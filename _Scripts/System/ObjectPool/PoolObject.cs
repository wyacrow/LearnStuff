using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Utils{
    /// <summary>
    /// 可放入对象池的对象基类
    /// </summary>
    public class PoolObject : MonoBehaviour, IObject
    {
        // 对象池引用
        private ObjectPool pool;
        
        /// <summary>
        /// 设置对象池引用
        /// </summary>
        public void SetPool(ObjectPool pool)
        {
            this.pool = pool;
        }
        
        /// <summary>
        /// 初始化对象
        /// </summary>
        public virtual void Init()
        {
            gameObject.SetActive(true);
        }

        /// <summary>
        /// 实例化对象
        /// </summary>
        public virtual GameObject Instantiate()
        {
            GameObject newObj = GameObject.Instantiate(this.gameObject);
            return newObj;
        }

        /// <summary>
        /// 重置对象状态
        /// </summary>
        public virtual void Reset()
        {
            gameObject.SetActive(false);
        }
        
        /// <summary>
        /// 将对象返回对象池
        /// </summary>
        public void ReturnToPool()
        {
            if (pool != null)
            {
                pool.ReturnObject(this);
            }
            else
            {
                GameObject.Destroy(gameObject);
            }
        }
    }
}