using Unity.VisualScripting;
using UnityEngine;

// This is required for the TURRET of a sentry
public class Sentry : Enemy
{
    [SerializeField] private SentryTurret turret;

    // Update is called once per frame
    protected override void Awake()
    {
        base.Awake();
        if (turret != null)
        {
            turret.Initialize(stats.minRotation, stats.maxRotation, stats.rotationSpeed);
        }
    }

    protected override void Update()
    {
        base.Update();
        if (target != null && los.CanSeeGO(target, stats.sightRange))
        {
            // rotate towards target
            turret.RotateTowards(target.transform);
            // if enemy is "close enough", fire
            if (true)
            {
                Attack();
            }
        }
        else
        {
            // rotate randomly
        }
    }



    protected override void Attack()
    {
        base.Attack();
    }
}
