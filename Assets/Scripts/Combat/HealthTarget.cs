using UnityEngine;

[RequireComponent(typeof(PooledObject))]
public abstract class HealthTarget : MonoBehaviour
{
    public float Health { get; private set; }
    public bool Alive => GetComponent<PooledObject>().IsRented && Health > 0;
    protected PoolService Pool;
    private SpriteRenderer visual;
    private MaterialPropertyBlock flash;
    private Coroutine flashRoutine;

    private void OnDisable()
    {
        if (flashRoutine != null) StopCoroutine(flashRoutine);
        flashRoutine = null;
        if (visual != null) visual.SetPropertyBlock(null);
    }

    private System.Collections.IEnumerator Flash()
    {
        visual ??= GetComponent<SpriteRenderer>();
        if (visual == null) yield break;
        flash ??= new MaterialPropertyBlock();
        flash.SetFloat("_Flash", 1);
        visual.SetPropertyBlock(flash);
        yield return new WaitForSeconds(0.09f);
        visual.SetPropertyBlock(null);
        flashRoutine = null;
    }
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
        else
        {
            if (flashRoutine != null) StopCoroutine(flashRoutine);
            flashRoutine = StartCoroutine(Flash());
        }
    }
    protected virtual void Defeated() { }
}
