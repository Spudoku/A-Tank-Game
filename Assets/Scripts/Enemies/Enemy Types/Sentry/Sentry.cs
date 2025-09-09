using UnityEngine;

// Sentries are defined as stationary turrets that fire at the nearest target.
public class Sentry : Enemy
{

    [Header("Turret")]
    [SerializeField] private TurretGeneric turret;
    [SerializeField] RelativeTo rotateRelative;

    [Header("Debug")]

    [SerializeField] Vector3 relative;


    [SerializeField] float maxRelativeRotation = 90f;


    [SerializeField] float targetAngle;
    [SerializeField] float actualAngle;
    private enum RelativeTo
    {
        parentTransformUP,
        parentTransformRight,
        Vector2UP,
    }

    Vector2 trajectory;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    protected override void Update()
    {
        base.Update();

        if (target != null)
        {
            ControlTurret();
        }
    }

    #region Turret
    private void ControlTurret()
    {
        // Control Turret
        if (turret != null)
        {
            Vector2? vector = WeaponAimer.GetTrajectory(turret.transform.position, target.transform.position, stats.primaryWeapon);

            if (vector.HasValue)
            {
                trajectory = vector.Value;
                turret.LookAtPoint((Vector3)trajectory + transform.position);
            }
            else
            {
                trajectory = Vector2.zero;
            }

            if (primaryUseTimer < 0)
            {
                Attack();
            }
        }
    }

    public void LookAtPoint(Vector3 point)
    {
        Debug.DrawLine(transform.position, point, Color.blue, 2f);
        Vector2 target = (point - transform.position).normalized;
        float targetAngle = Vector2.SignedAngle(relative, target);

        Quaternion rotation = Quaternion.Euler(0, 0, targetAngle);
        transform.right = rotation * relative;

    }
    #endregion
}
