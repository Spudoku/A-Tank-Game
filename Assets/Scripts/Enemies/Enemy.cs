using UnityEngine;

[RequireComponent(typeof(DamageableObject))]
// [RequireComponent(typeof(TargetFinder))]
// [RequireComponent(typeof(LineOfSight))]
public class Enemy : MonoBehaviour
{
    [Header("Basics")]
    [SerializeField] protected EnemyStats stats;

    [SerializeField] protected LineOfSight los;
    [SerializeField] protected TargetFinder targetFinder;
    [SerializeField] protected DamageableObject damageableObject;

    [SerializeField] protected Transform launchPoint;

    [Header("Current state")]
    [SerializeField] protected GameObject target;

    [SerializeField] protected int currentPrimaryAmmo;
    [SerializeField] protected float primaryUseTimer;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    protected virtual void Awake()
    {
        damageableObject = GetComponent<DamageableObject>();
        damageableObject.MaxHealth = stats.maxHP;
        damageableObject.CurHealth = stats.startingHP;
        damageableObject.team = stats.team;

        // los = GetComponent<LineOfSight>();
        // targetFinder = GetComponent<TargetFinder>();
        if (targetFinder != null)
        {
            targetFinder.Initialize(los, stats.sightRange, stats.requireLOS, stats.team);
        }


        currentPrimaryAmmo = stats.primaryAmmo;
        if (stats.infintePrimaryAmmo)
        {
            currentPrimaryAmmo = 10000000;
        }

    }

    // Update is called once per frame
    protected virtual void Update()
    {
        if (targetFinder != null)
        {
            target = targetFinder.target;
        }

        primaryUseTimer -= Time.deltaTime;
    }

    protected virtual void FixedUpdate()
    {

    }

    protected virtual void Move()
    {

    }

    protected virtual void Attack()
    {
        if (primaryUseTimer < 0 && stats.primaryWeapon != null && currentPrimaryAmmo > 0)
        {
            if (launchPoint == null)
            {
                Debug.Log("[Enemy.Attack] Error: no launch point set to this enemy!");
                return;
            }
            primaryUseTimer = stats.primaryWeapon.useSpeed;
            currentPrimaryAmmo--;
            stats.primaryWeapon.Use(launchPoint.position, launchPoint.rotation);
        }
    }
}
