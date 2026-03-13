using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ObjectPooling : SingletonPattern<ObjectPooling>
{
    private Dictionary<string, ComponentObjectPooling> pools = new Dictionary<string, ComponentObjectPooling>();
    private List<GameObject> activeObjects = new();

    public void CreatePool(string key, GameObject prefab, int initialSize = 10, Transform parent = null)
    {
        if (!pools.ContainsKey(key))
        {
            ComponentObjectPooling pool = new ComponentObjectPooling(prefab, initialSize, transform);
            pools.Add(key, pool);
        }

    }

    public void RegisterObj(GameObject obj, string key)
    {
        if (!pools.ContainsKey(key))
        {
            CreatePool(key, obj, 0);
        }
        pools[key].RegisterObj(obj);
    }

    public GameObject Spawn(string key, Transform parent = null)
    {
        GameObject obj = null;
        if (pools.ContainsKey(key))
        {
            obj = pools[key].Get();
            activeObjects.Add(obj);
            obj.transform.SetParent(parent);
        }
        return obj;
    }

    public void Despawn(GameObject obj, string key)
    {
        if (pools.ContainsKey(key))
        {
            activeObjects.Remove(obj);
            pools[key].Return(obj);
        }
        else
        {
            Debug.LogWarning($"Pool '{key}' không tồn tại!");
            Destroy(obj);
        }
    }

    public void ReturnPoolParent()
    {
        foreach(GameObject obj in activeObjects)
        {
            obj.SetActive(false);
            obj.transform.SetParent(transform);
        }
        activeObjects.Clear();
    }
}

