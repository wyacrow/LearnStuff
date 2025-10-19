using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Utils{
    /// <summary>
    /// 对象池类
    /// </summary>
    public class ObjectPool
    {
    // 可用对象队列
    private Queue<PoolObject> availableObjects = new Queue<PoolObject>();
    
    // 对象预制体
    private PoolObject prefab;
    
    // 对象池名称（用于调试）
    private string poolName;
    
    /// <summary>
    /// 当前池中可用对象数量
    /// </summary>
    public int AvailableCount => availableObjects.Count;
    
    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="prefab">对象预制体</param>
    /// <param name="initialCount">初始对象数量</param>
    /// <param name="poolName">对象池名称</param>
    public ObjectPool(PoolObject prefab, int initialCount = 0, string poolName = "")
    {
        this.prefab = prefab;
        this.poolName = poolName;
        
        // 预先创建指定数量的对象
        for (int i = 0; i < initialCount; i++)
        {
            PoolObject obj = CreateObject();
            ReturnObject(obj);
        }
    }
    
    /// <summary>
    /// 创建新对象
    /// </summary>
    private PoolObject CreateObject()
    {
        GameObject objGO = prefab.Instantiate();
        PoolObject obj = objGO.GetComponent<PoolObject>();
        obj.SetPool(this);
        obj.Reset();
        return obj;
    }
    
    /// <summary>
    /// 从对象池获取对象
    /// </summary>
    public PoolObject GetObject()
    {
        PoolObject obj;
        
        // 如果有可用对象，则从队列中取出
        if (availableObjects.Count > 0)
        {
            obj = availableObjects.Dequeue();
        }
        else
        {
            // 否则创建新对象
            obj = CreateObject();
        }
        
        obj.Init();
        return obj;
    }
    
    /// <summary>
    /// 将对象返回对象池
    /// </summary>
    public void ReturnObject(PoolObject obj)
    {
        if (obj == null) return;
        
        obj.Reset();
        availableObjects.Enqueue(obj);
    }
    
    /// <summary>
    /// 预加载指定数量的对象
    /// </summary>
    public void Preload(int count)
    {
        for (int i = 0; i < count; i++)
        {
            PoolObject obj = CreateObject();
            ReturnObject(obj);
        }
    }
    
    /// <summary>
    /// 清理对象池（销毁所有对象）
    /// </summary>
    public void Clear()
    {
        while (availableObjects.Count > 0)
        {
            PoolObject obj = availableObjects.Dequeue();
            if (obj != null && obj.gameObject != null)
            {
                GameObject.Destroy(obj.gameObject);
            }
        }
    }
}
}