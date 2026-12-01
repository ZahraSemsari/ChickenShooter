using UnityEngine;
using UnityEngine.InputSystem;

public sealed class PlayerCombat : MonoBehaviour
{
    [SerializeField] private InputActionAsset inputActions;
    [SerializeField] private WeaponDataSO[] weapons;
    [SerializeField] private float invulnerabilityDuration = 1.5f;
    private InputAction fire;
    private InputAction bomb;
    private PoolService pool;
    private WeaponDataSO weapon;
    private float nextShot;
    private float invulnerableUntil;
    private SpriteRenderer visual;
    public WeaponDataSO CurrentWeapon => weapon;
    public bool Invulnerable => Time.time < invulnerableUntil;
    private void Awake()
    {
        visual = GetComponent<SpriteRenderer>();
        pool = FindAnyObjectByType<PoolService>();
    }
    private void OnEnable()
    {
        fire = inputActions.FindAction("Fire/Fire", true);
        bomb = inputActions.FindAction("Bomb/Bomb", true);
        fire.Enable();
        bomb.Enable();
        GameEvents.WeaponLevelChanged += SelectWeapon;
        GameEvents.PlayerDamaged += BeginInvulnerability;
        GameEvents.LivesChanged += OnLivesChanged;
        if (GameManager.Instance != null) SelectWeapon(GameManager.Instance.WeaponPowerLevel);
    }
    private void Start() { SelectWeapon(GameManager.Instance.WeaponPowerLevel); }
    private void OnDisable()
    {
        fire?.Disable();
        bomb?.Disable();
        GameEvents.WeaponLevelChanged -= SelectWeapon;
        GameEvents.PlayerDamaged -= BeginInvulnerability;
        GameEvents.LivesChanged -= OnLivesChanged;
        if (visual != null) visual.enabled = true;
    }
    private void SelectWeapon(int level)
    {
        weapon = System.Array.Find(weapons, data => data != null && data.PowerLevel == level);
    }
    private void BeginInvulnerability() { invulnerableUntil = Time.time + invulnerabilityDuration; }
    private void OnLivesChanged(int lives)
    {
        if (lives <= 0)
        {
            GetComponent<PlayerController>().enabled = false;
            enabled = false;
        }
    }
    private void Update()
    {
        if (GameManager.Instance == null || GameManager.Instance.Lives <= 0) return;
        visual.enabled = !Invulnerable || ((int)(Time.time * 12) % 2 == 0);
        if (fire.IsPressed() && Time.time >= nextShot) Fire();
        if (bomb.WasPressedThisFrame()) UseBomb();
    }
    public int Fire()
    {
        if (weapon == null || GameManager.Instance.Lives <= 0 || Time.time < nextShot) return 0;
        nextShot = Time.time + 1f / weapon.FireRate;
        var directions = ShotPattern.Directions(weapon.ProjectilePattern);
        for (int i = 0; i < directions.Length; i++)
        {
            var position = transform.position + new Vector3(ShotPattern.Offset(weapon.ProjectilePattern, i), 0.55f, 0);
            pool.Rent(weapon.ProjectilePrefab, position, go =>
                go.GetComponent<PlayerProjectile>().Initialize(directions[i], weapon.ProjectileSpeed, weapon.Damage));
        }
        GameEvents.Play(GameCue.Shot, transform.position);
        return directions.Length;
    }
    public bool UseBomb()
    {
        if (GameManager.Instance.Lives <= 0 || !GameManager.Instance.TryUseBomb()) return false;
        foreach (var chicken in FindObjectsByType<ChickenController>()) chicken.Damage(float.MaxValue);
        foreach (var egg in FindObjectsByType<EggProjectile>()) egg.Damage(float.MaxValue);
        foreach (var boss in FindObjectsByType<StageBoss>()) boss.Damage(boss.MaxHealth * 0.18f);
        GameEvents.Play(GameCue.Bomb, transform.position);
        return true;
    }
    public bool ReceiveHit()
    {
        return !Invulnerable && GameManager.Instance != null && GameManager.Instance.TryLoseLife();
    }
    private void OnTriggerEnter2D(Collider2D other)
    {
        var hazard = other.GetComponent<HealthTarget>();
        if (hazard == null || !hazard.Alive) return;
        if (ReceiveHit() && hazard is EggProjectile) hazard.GetComponent<PooledObject>().Return();
    }
}
