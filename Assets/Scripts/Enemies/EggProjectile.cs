using UnityEngine;

public sealed class EggProjectile : HealthTarget
{
    private float speed;
    private float remaining;
    private Vector2 direction;
    public void Initialize(PoolService pool, float velocity, Vector2? heading = null)
    {
        ResetHealth(1, pool);
        speed = velocity;
        direction = heading ?? Vector2.down;
        remaining = 12;
    }
    protected override void Defeated() => GameEvents.Play(GameCue.EggBreak, transform.position);

    private void FixedUpdate()
    {
        GetComponent<Rigidbody2D>().MovePosition((Vector2)transform.position + direction * speed * Time.fixedDeltaTime);
        remaining -= Time.fixedDeltaTime;
        if (remaining <= 0 || transform.position.y < -7) GetComponent<PooledObject>().Return();
    }
}
