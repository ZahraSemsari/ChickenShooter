using UnityEngine;

public sealed class StageBoss : HealthTarget
{
    public enum Phase { Entering, Barrage, Dive, Enraged, Defeated }
    [SerializeField] private string bossName;
    [SerializeField, Min(1)] private float maxHealth = 220;
    [SerializeField, Min(1)] private float shotSpeed = 4;
    [SerializeField, Min(1)] private float diveSpeed = 6;
    [SerializeField, Min(3)] private int fanSize = 5;
    private WaveController wave;
    private WaveDataSO minions;
    private Transform player;
    private Rigidbody2D body;
    private Vector2 diveTarget;
    private float elapsed;
    private float nextAttack;
    private bool returning;
    public string BossName => bossName;
    public float MaxHealth => maxHealth;
    public Phase State { get; private set; }

    public void Initialize(PoolService pool, WaveController waves, WaveDataSO minionData, Transform target)
    {
        ResetHealth(maxHealth, pool);
        wave = waves;
        minions = minionData;
        player = target;
        body = GetComponent<Rigidbody2D>();
        Enter(Phase.Entering);
    }

    private void Enter(Phase phase)
    {
        State = phase;
        elapsed = 0;
        nextAttack = 0;
        returning = false;
        if (phase == Phase.Dive)
        {
            float width = Camera.main.orthographicSize * Camera.main.aspect - 1;
            diveTarget = new Vector2(Mathf.Clamp(player.position.x, -width, width), -2.8f);
        }
    }

    private void FixedUpdate()
    {
        if (!Alive || GameManager.Instance.Lives == 0) return;
        elapsed += Time.fixedDeltaTime;
        if (State != Phase.Entering && State != Phase.Enraged && Health < MaxHealth * 0.3f)
            Enter(Phase.Enraged);

        switch (State)
        {
            case Phase.Entering:
                if (Move(Vector2.up * 3, 3)) Enter(Phase.Barrage);
                break;
            case Phase.Barrage:
                Move(new Vector2(Mathf.Sin(elapsed) * 2.2f, 3), 4);
                if (elapsed >= nextAttack)
                {
                    FireFan(fanSize, 12);
                    nextAttack += 1.1f;
                }
                if (elapsed >= 4.4f) Enter(Phase.Dive);
                break;
            case Phase.Dive:
                if (elapsed >= nextAttack)
                {
                    FireFan(3, 30);
                    nextAttack += 0.45f;
                }
                if (!returning) returning = Move(diveTarget, diveSpeed);
                else if (Move(Vector2.up * 3, diveSpeed)) Enter(Phase.Barrage);
                break;
            case Phase.Enraged:
                Move(new Vector2(Mathf.Sin(elapsed * 2.4f) * 2.6f, 2.7f), 6);
                if (elapsed >= nextAttack)
                {
                    FireFan(fanSize + 2, 14);
                    nextAttack += 0.55f;
                }
                if (elapsed > 1 && Mathf.FloorToInt(elapsed / 3.5f) > Mathf.FloorToInt((elapsed - Time.fixedDeltaTime) / 3.5f))
                    Summon();
                break;
        }
    }

    private bool Move(Vector2 target, float speed)
    {
        var next = Vector2.MoveTowards(body.position, target, speed * Time.fixedDeltaTime);
        body.MovePosition(next);
        return next == target;
    }

    private void FireFan(int count, float separation)
    {
        GameEvents.Play(GameCue.Cluck, transform.position);
        for (int i = 0; i < count; i++)
        {
            float angle = (i - (count - 1) * 0.5f) * separation * Mathf.Deg2Rad;
            var direction = new Vector2(Mathf.Sin(angle), -Mathf.Cos(angle));
            Pool.Rent(wave.EggPrefab, transform.position + Vector3.down * 0.75f,
                go => go.GetComponent<EggProjectile>().Initialize(Pool, shotSpeed, direction));
        }
    }

    private void Summon()
    {
        if (FindObjectsByType<ChickenController>().Length >= 4) return;
        for (int side = -1; side <= 1; side += 2)
        {
            float x = side * 2.4f;
            Pool.Rent(minions.EnemyPrefab, new Vector3(x, 5.6f), go =>
            {
                go.GetComponent<ChickenController>().Initialize(Pool, minions, new Vector2(x, 1.8f),
                    player, wave.EggPrefab, wave.GiftPrefab, wave.FoodPrefab);
            });
        }
    }

    protected override void Defeated()
    {
        Enter(Phase.Defeated);
        GameManager.Instance.AddScore(1000);
        GameEvents.Play(GameCue.Bomb, transform.position);
    }
}
