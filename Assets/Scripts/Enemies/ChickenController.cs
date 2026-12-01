using UnityEngine;

public sealed class ChickenController : HealthTarget
{
    private WaveDataSO data;
    private Vector2 start;
    private Vector2 slot;
    private Vector2 diveDirection;
    private GameObject eggPrefab;
    private GameObject giftPrefab;
    private GameObject foodPrefab;
    private Transform player;
    private float entryProgress;
    private float eggAt;
    private float diveAt;
    public bool Diving { get; private set; }
    public bool InFormation => entryProgress >= 1 && !Diving;
    public void Initialize(PoolService pool, WaveDataSO wave, Vector2 target, Transform targetPlayer, GameObject egg, GameObject gift, GameObject food = null)
    {
        ResetHealth(wave.EnemyHealth, pool);
        data = wave;
        start = transform.position;
        slot = target;
        player = targetPlayer;
        eggPrefab = egg;
        giftPrefab = gift;
        foodPrefab = food;
        entryProgress = 0;
        Diving = false;
        eggAt = Time.time + Random.Range(0.5f, wave.EggThrowInterval);
        diveAt = Time.time + wave.DiveInterval + Random.Range(0, wave.DiveInterval);
    }
    public static Vector2 Curve(Vector2 from, Vector2 to, Vector2 bend, float t)
    {
        var control = (from + to) * 0.5f + bend;
        return (1 - t) * (1 - t) * from + 2 * (1 - t) * t * control + t * t * to;
    }
    private void FixedUpdate()
    {
        var body = GetComponent<Rigidbody2D>();
        if (Diving)
        {
            body.MovePosition(body.position + diveDirection * data.DiveSpeed * Time.fixedDeltaTime);
            if (Mathf.Abs(body.position.x) > 15 || body.position.y < -7) GetComponent<PooledObject>().Return();
            return;
        }
        if (entryProgress < 1)
        {
            entryProgress = Mathf.Min(1, entryProgress + data.MovementSpeed * Time.fixedDeltaTime / Mathf.Max(1, Vector2.Distance(start, slot) + data.EntryBend.magnitude));
            body.MovePosition(Curve(start, slot, data.EntryBend, entryProgress));
            return;
        }
        body.MovePosition(slot + Vector2.right * (Mathf.Sin(Time.time * data.MovementSpeed * 0.5f) * 0.5f));
        if (Time.time >= diveAt)
        {
            diveAt = Time.time + data.DiveInterval;
            if (player != null && Random.value < data.DiveChance)
            {
                Diving = true;
                var direction = (Vector2)player.position - body.position;
                direction.y = Mathf.Min(-1, direction.y);
                diveDirection = direction.normalized;
                return;
            }
        }
        if (Time.time >= eggAt)
        {
            eggAt = Time.time + data.EggThrowInterval * Random.Range(1 - data.EggTimingVariation, 1 + data.EggTimingVariation);
            GameEvents.Play(GameCue.Cluck, transform.position);
            Pool.Rent(eggPrefab, transform.position + Vector3.down * 0.4f, go => go.GetComponent<EggProjectile>().Initialize(Pool, data.EggSpeed));
        }
    }
    protected override void Defeated()
    {
        GameManager.Instance.AddScore(data.DefeatScore);
        GameEvents.Play(GameCue.Feather, transform.position);
        if (foodPrefab != null) Pool.Rent(foodPrefab, transform.position + Vector3.left * 0.15f);
        if (Random.value < data.GiftChance)
            Pool.Rent(giftPrefab, transform.position);
    }
}
