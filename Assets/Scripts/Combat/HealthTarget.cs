using UnityEngine;

[RequireComponent(typeof(PooledObject))]
public abstract class HealthTarget : MonoBehaviour
{
    public float Health { get; private set; }
    public bool Alive => GetComponent<PooledObject>().IsRented && Health > 0;
    protected PoolService Pool;
    public void ResetHealth(float health, PoolService pool)
    {
        Health = health;
        Pool = pool;
    }
    public void Damage(float damage)
    {
        if (!Alive || damage <= 0) return;
        Health = Mathf.Max(0, Health - damage);
        if (Health <= 0)
        {
            Defeated();
            GetComponent<PooledObject>().Return();
        }
    }
    protected virtual void Defeated() { }
}
