using System;
using System.Collections.Generic;
using UnityEngine;

public sealed class PoolService : MonoBehaviour
{
    private readonly Dictionary<GameObject, Stack<PooledObject>> available = new();
    private Transform staging;
    public PooledObject Rent(GameObject prefab, Vector3 position, Action<GameObject> initialize = null)
    {
        if (prefab == null) throw new ArgumentNullException(nameof(prefab));
        if (staging == null)
        {
            staging = new GameObject("Pool staging").transform;
            staging.SetParent(transform);
            staging.gameObject.SetActive(false);
        }
        if (!available.TryGetValue(prefab, out var stack)) available[prefab] = stack = new();
        PooledObject item = null;
        while (stack.Count > 0 && item == null) item = stack.Pop();
        if (item == null)
        {
            var instance = Instantiate(prefab, staging);
            item = instance.GetComponent<PooledObject>();
            if (item == null) item = instance.AddComponent<PooledObject>();
            item.Owner = this;
            item.Prefab = prefab;
        }
        item.gameObject.SetActive(false);
        item.transform.SetParent(transform);
        item.transform.SetPositionAndRotation(position, Quaternion.identity);
        item.IsRented = true;
        initialize?.Invoke(item.gameObject);
        item.gameObject.SetActive(true);
        return item;
    }
    internal void Release(PooledObject item)
    {
        if (available.TryGetValue(item.Prefab, out var stack)) stack.Push(item);
    }
    public void ReturnAll()
    {
        foreach (var item in GetComponentsInChildren<PooledObject>()) item.Return();
    }
}
