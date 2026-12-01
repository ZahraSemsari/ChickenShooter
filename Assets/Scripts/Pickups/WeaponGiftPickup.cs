using UnityEngine;

public sealed class WeaponGiftPickup : MonoBehaviour
{
    private float remaining;
    private void OnEnable() { remaining = 15; }
    private void Update()
    {
        transform.position += Vector3.down * Time.deltaTime;
        remaining -= Time.deltaTime;
        if (remaining <= 0) GetComponent<PooledObject>().Return();
    }
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.GetComponent<PlayerCombat>() == null || !GetComponent<PooledObject>().IsRented || GameManager.Instance.Lives <= 0) return;
        GetComponent<PooledObject>().Return();
        GameManager.Instance.UpgradeWeapon();
        GameEvents.Play(GameCue.Pickup, transform.position);
    }
}
