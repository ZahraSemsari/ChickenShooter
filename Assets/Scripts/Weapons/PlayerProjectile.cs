using UnityEngine;

public sealed class PlayerProjectile : MonoBehaviour
{
    private Vector2 velocity;
    private float damage;
    private float remaining;
    public void Initialize(Vector2 direction, float speed, float amount)
    {
        velocity = direction.normalized * speed;
        damage = amount;
        remaining = 5;
        GetComponent<Rigidbody2D>().linearVelocity = Vector2.zero;
    }
    private void FixedUpdate()
    {
        GetComponent<Rigidbody2D>().MovePosition((Vector2)transform.position + velocity * Time.fixedDeltaTime);
        remaining -= Time.fixedDeltaTime;
        if (remaining <= 0) GetComponent<PooledObject>().Return();
    }
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!GetComponent<PooledObject>().IsRented) return;
        var target = other.GetComponent<HealthTarget>();
        if (target == null || !target.Alive) return;
        target.Damage(damage);
        GetComponent<PooledObject>().Return();
    }
}
