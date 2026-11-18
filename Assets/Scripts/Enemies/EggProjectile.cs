using UnityEngine;

public sealed class EggProjectile : HealthTarget
{
    private float speed;
    private float remaining;
    public void Initialize(PoolService pool, float velocity)
    {
        ResetHealth(1, pool);
        speed = velocity;
        remaining = 12;
    }
    private void FixedUpdate()
    {
        GetComponent<Rigidbody2D>().MovePosition((Vector2)transform.position + Vector2.down * speed * Time.fixedDeltaTime);
        remaining -= Time.fixedDeltaTime;
        if (remaining <= 0 || transform.position.y < -7) GetComponent<PooledObject>().Return();
    }
}
