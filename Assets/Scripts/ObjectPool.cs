using System.Collections.Generic;
using UnityEngine;

public class ObjectPool : MonoBehaviour
{
    [System.Serializable]
    public class Pool
    {
        public string poolName;
        public GameObject pooledObject;
        public int poolSize = 10;

        [HideInInspector]
        public List<GameObject> objects;
    }

    public List<Pool> pools = new List<Pool>();

    void Start()
    {
        InitializePools();
    }

    void InitializePools()
    {
        foreach (Pool pool in pools)
        {
            pool.objects = new List<GameObject>();

            for (int i = 0; i < pool.poolSize; i++)
            {
                GameObject obj = Instantiate(pool.pooledObject);
                obj.SetActive(false);
                pool.objects.Add(obj);
            }
        }
    }

    public GameObject GetObjectFromPool(string poolName)
    {
        Pool pool = pools.Find(p => p.poolName == poolName);

        if (pool == null)
        {
            Debug.LogWarning("Pool not found: " + poolName);
            return null;
        }

        foreach (GameObject obj in pool.objects)
        {
            if (!obj.activeInHierarchy)
            {
                obj.SetActive(true);
                return obj;
            }
        }

        // Expandanble
        GameObject newObj = Instantiate(pool.pooledObject);
        newObj.SetActive(true);
        pool.objects.Add(newObj);

        return newObj;
    }

    public void ReturnObjectToPool(GameObject obj)
    {
        obj.SetActive(false);
    }
}