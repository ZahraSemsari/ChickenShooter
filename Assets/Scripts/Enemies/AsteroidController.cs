using UnityEngine;

public sealed class AsteroidController : HealthTarget
{
    private float speed;
    public void Initialize(PoolService pool, WaveDataSO data)
    {
        ResetHealth(data.AsteroidHealth, pool);
        speed = data.AsteroidMovementSpeed;
    }
    private void FixedUpdate()
    {
        GetComponent<Rigidbody2D>().MovePosition((Vector2)transform.position + Vector2.down * speed * Time.fixedDeltaTime);
        if (transform.position.y < -7) GetComponent<PooledObject>().Return();
    }
    protected override void Defeated() { GameManager.Instance.AddScore(50); }
}
