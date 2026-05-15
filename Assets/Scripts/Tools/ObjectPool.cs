using UnityEngine;
using System.Collections.Generic;

public class ObjectPool<T> where T : Component {
    private Queue<T> pool = new Queue<T>();
    private Transform parent;
    private T prefab;

    // 初始化对象池参数设置预制体与父节点
    public ObjectPool(T prefab, int initialCount, Transform parent = null) {
        this.prefab = prefab;
        this.parent = parent;
        for (int i = 0; i < initialCount; i++) {
            CreateInstance();
        }
    }

    // 创建新实例并放入池中
    private T CreateInstance() {
        T instance = Object.Instantiate(prefab, Vector3.zero, Quaternion.identity, parent);
        instance.gameObject.SetActive(false);
        pool.Enqueue(instance);
        return instance;
    }

    // 从池中获取对象若无则自动创建
    public T Get() {
        T instance = pool.Count > 0 ? pool.Dequeue() : CreateInstance();
        instance.gameObject.SetActive(true);
        return instance;
    }

    // 归还对象至池中并隐藏
    public void Return(T instance) {
        if (instance == null) return;
        instance.gameObject.SetActive(false);
        pool.Enqueue(instance);
    }

    // 清空池中所有对象并销毁
    public void Clear() {
        while (pool.Count > 0) {
            T instance = pool.Dequeue();
            Object.Destroy(instance.gameObject);
        }
    }
}
