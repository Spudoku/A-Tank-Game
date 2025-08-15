using UnityEngine;

[RequireComponent(typeof(DamageableObject))]
[RequireComponent(typeof(TargetFinder))]
[RequireComponent(typeof(LineOfSight))]
public class Enemy : MonoBehaviour
{
    [Header("Basics")]
    [SerializeField] protected EnemyStats stats;

    [SerializeField] protected LineOfSight los;
    [SerializeField] protected TargetFinder targetFinder;
    [SerializeField] protected DamageableObject damageableObject;

    [Header("Current state")]
    [SerializeField] protected GameObject target;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        damageableObject = GetComponent<DamageableObject>();
        damageableObject.MaxHealth = stats.maxHP;
        damageableObject.CurHealth = stats.startingHP;
        damageableObject.team = stats.team;

        los = GetComponent<LineOfSight>();
        targetFinder = GetComponent<TargetFinder>();
        targetFinder.Initialize(los, stats.sightRange, stats.team);
    }

    // Update is called once per frame
    void Update()
    {
        target = targetFinder.target;
    }

    protected void Move()
    {

    }
}
