using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Utils{
    /// <summary>
    /// 对象池管理器 - 全局单例
    /// </summary>
    public class ObjectPoolManager : Singleton<ObjectPoolManager>
    {
        // 对象池字典，以预制体为键
        private Dictionary<GameObject, ObjectPool> pools = new Dictionary<GameObject, ObjectPool>();
        
        // 对象到预制体的映射（用于返回对象池时查找）
        private Dictionary<GameObject, GameObject> instanceToPrefabMap = new Dictionary<GameObject, GameObject>();
        
        /// <summary>
        /// 初始化单例实例
        /// </summary>
        protected override void Awake()
        {
            base.Awake(); // 调用父类的Awake方法
            // 初始化逻辑可以在这里添加
        }
        
        /// <summary>
        /// 创建对象池
        /// </summary>
        /// <param name="prefab">预制体</param>
        /// <param name="initialCount">初始对象数量</param>
        /// <param name="poolName">对象池名称</param>
        public ObjectPool CreatePool(GameObject prefab, int initialCount = 0, string poolName = "")
        {
            if (prefab == null)
            {
                Debug.LogError("Cannot create pool with null prefab");
                return null;
            }
            
            PoolObject poolObject = prefab.GetComponent<PoolObject>();
            if (poolObject == null)
            {
                Debug.LogError($"Prefab {prefab.name} doesn't have PoolObject component");
                return null;
            }
            
            if (pools.ContainsKey(prefab))
            {
                Debug.LogWarning($"Pool for {prefab.name} already exists");
                return pools[prefab];
            }
            
            ObjectPool pool = new ObjectPool(poolObject, initialCount, poolName);
            pools[prefab] = pool;
            return pool;
        }
        
        /// <summary>
        /// 获取对象
        /// </summary>
        /// <param name="prefab">预制体</param>
        public GameObject GetObject(GameObject prefab)
        {
            if (prefab == null)
            {
                Debug.LogError("Cannot get object with null prefab");
                return null;
            }
            
            // 如果不存在对应的对象池，则创建一个
            if (!pools.ContainsKey(prefab))
            {
                CreatePool(prefab);
            }
            
            ObjectPool pool = pools[prefab];
            PoolObject poolObject = pool.GetObject();
            GameObject obj = poolObject.gameObject;
            
            // 记录对象与预制体的映射关系
            instanceToPrefabMap[obj] = prefab;
            
            return obj;
        }
        
        /// <summary>
        /// 返回对象到对象池
        /// </summary>
        /// <param name="obj">要返回的对象</param>
        public void ReturnObject(GameObject obj)
        {
            if (obj == null) return;
            
            // 查找对象对应的预制体
            if (instanceToPrefabMap.TryGetValue(obj, out GameObject prefab))
            {
                if (pools.ContainsKey(prefab))
                {
                    PoolObject poolObject = obj.GetComponent<PoolObject>();
                    if (poolObject != null)
                    {
                        pools[prefab].ReturnObject(poolObject);
                    }
                    else
                    {
                        // 如果对象没有PoolObject组件，则直接销毁
                        Destroy(obj);
                    }
                }
                else
                {
                    // 如果找不到对应的对象池，则直接销毁对象
                    Destroy(obj);
                }
                
                // 移除映射关系
                instanceToPrefabMap.Remove(obj);
            }
            else
            {
                // 如果找不到映射关系，则直接销毁对象
                Destroy(obj);
            }
        }
        
        /// <summary>
        /// 预加载对象
        /// </summary>
        /// <param name="prefab">预制体</param>
        /// <param name="count">预加载数量</param>
        public void Preload(GameObject prefab, int count)
        {
            if (!pools.ContainsKey(prefab))
            {
                CreatePool(prefab);
            }
            
            pools[prefab].Preload(count);
        }
        
        /// <summary>
        /// 清理所有对象池
        /// </summary>
        public void ClearAllPools()
        {
            foreach (var pool in pools.Values)
            {
                pool.Clear();
            }
            pools.Clear();
            instanceToPrefabMap.Clear();
        }
        
        /// <summary>
        /// 当对象被销毁时清理资源
        /// </summary>
        protected override void OnDestroy()
        {
            base.OnDestroy(); // 调用父类的OnDestroy方法
            ClearAllPools();
        }
    }
}