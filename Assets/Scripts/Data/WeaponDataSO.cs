
using UnityEngine;

public enum ProjectilePattern
{
    Single,     
    Double,    
    Spread      
}

[CreateAssetMenu(
    fileName = "NewWeaponData",
    menuName = "Chicken Shooter/Weapon Data"
)]

public class WeaponDataSO : ScriptableObject
{
    [Header("Weapon Information")]

    [SerializeField]
    private string weaponName;

    [SerializeField, Range(1, 3)]
    private int powerLevel = 1;

    [SerializeField]
    private Sprite weaponSprite;


    [Header("Projectile Settings")]

    [SerializeField]
    private GameObject projectilePrefab;

    [SerializeField, Min(0.1f)]
    private float damage = 10f;

    [SerializeField, Min(0.1f)]
    private float projectileSpeed = 10f;

    [SerializeField, Min(0.1f)]
    private float fireRate = 2f;


    [Header("Firing Pattern")]

    [SerializeField]
    private ProjectilePattern projectilePattern =
        ProjectilePattern.Single;




    public string WeaponName => weaponName;

    public int PowerLevel => powerLevel;

    public Sprite WeaponSprite => weaponSprite;

    public GameObject ProjectilePrefab => projectilePrefab;

    public float Damage => damage;

    public float ProjectileSpeed => projectileSpeed;

    public float FireRate => fireRate;

    public ProjectilePattern ProjectilePattern =>
        projectilePattern;
}
