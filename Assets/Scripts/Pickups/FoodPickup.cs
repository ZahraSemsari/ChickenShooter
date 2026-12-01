using UnityEngine;

public sealed class FoodPickup : MonoBehaviour
{
    private float ttl;
    private void OnEnable() => ttl = 12;
    private void Update()
    {
        transform.position += Vector3.down * (1.6f * Time.deltaTime);
        ttl -= Time.deltaTime;
        if (ttl <= 0 || transform.position.y < -6) GetComponent<PooledObject>().Return();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        var item = GetComponent<PooledObject>();
        if (!item.IsRented || !other.TryGetComponent<PlayerCombat>(out var player) ||
            !player.isActiveAndEnabled || GameManager.Instance.Lives == 0) return;
        GameEvents.Play(GameCue.Pickup, transform.position);
        item.Return();
        GameManager.Instance.CollectFood(25);
    }
}
