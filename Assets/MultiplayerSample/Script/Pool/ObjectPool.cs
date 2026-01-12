using System.Collections.Generic;
using UnityEngine;

public class ObjectPool<T> where T : Component
{
    private readonly T prefab;
    private readonly Queue<T> objects = new Queue<T>();
    private readonly Transform initialParent;

    public ObjectPool(T prefab, int initialSize, Transform parent = null)
    {
        this.prefab = prefab;
        this.initialParent = parent;
        
        for (int i = 0; i < initialSize; i++)
        {
            var obj = GameObject.Instantiate(prefab, parent);
            obj.gameObject.SetActive(false);
            objects.Enqueue(obj);
        }
    }

    public T GetObject()
    {
        if (objects.Count > 0)
        {
            var obj = objects.Dequeue();
            obj.gameObject.SetActive(true);
            SetParent(obj.transform, null);
            return obj;
        }
        else
        {
            var obj = GameObject.Instantiate(prefab, null);
            return obj;
        }
    }

    public void ReturnObject(T obj)
    {
        obj.gameObject.SetActive(false);
        SetParent(obj.transform, initialParent);
        objects.Enqueue(obj);
    }

    private void SetParent(Transform objTransform, Transform parent)
    {
        objTransform.SetParent(parent);
    }
}