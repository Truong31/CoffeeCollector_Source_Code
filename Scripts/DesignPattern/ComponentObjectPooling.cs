using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ComponentObjectPooling
{
    private Queue<GameObject> poolQueue = new Queue<GameObject>();
    private GameObject prefab;
    private Transform parent;

    public ComponentObjectPooling(GameObject prefab, int initialSize, Transform parent = null)
    {
        this.prefab = prefab;
        this.parent = parent;

        for (int i = 0; i < initialSize; i++)
        {
            GameObject obj = Object.Instantiate(prefab, parent);
            obj.SetActive(false);
            poolQueue.Enqueue(obj);
        }
    }

    public void RegisterObj(GameObject obj)
    {
        poolQueue.Enqueue(obj);
    }

    public GameObject Get()
    {
        if (poolQueue.Count == 0)
        {
            GameObject newObj = Object.Instantiate(prefab, parent);
            newObj.SetActive(false);
            poolQueue.Enqueue(newObj);
        }

        GameObject obj = poolQueue.Dequeue();
        obj.SetActive(true);
        return obj;
    }

    public void Return(GameObject obj)
    {
        obj.SetActive(false);
        poolQueue.Enqueue(obj);
    }
}
