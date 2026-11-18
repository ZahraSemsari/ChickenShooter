using System;
using UnityEngine;

public sealed class PooledObject : MonoBehaviour
{
    internal PoolService Owner;
    internal GameObject Prefab;
    public bool IsRented { get; internal set; }
    public event Action Returned;
    public void Return()
    {
        if (!IsRented) return;
        IsRented = false;
        var callback = Returned;
        Returned = null;
        gameObject.SetActive(false);
        callback?.Invoke();
        if (Owner != null) Owner.Release(this);
    }
}
