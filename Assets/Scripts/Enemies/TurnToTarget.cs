using System.Runtime.CompilerServices;
using UnityEngine;


[RequireComponent(typeof(TargetFinder))]
public class TurnToTarget : MonoBehaviour
{
    // a test script meant to test static methods in WeaponAimer


    TargetFinder targetFinder;


    [SerializeField] private GameObject target;
    [SerializeField] private Vector2 trajectory;
    [SerializeField] Weapon weapon;

    [Header("Debug")]
    [SerializeField] private float shootTimer;

    private Vector2 relative = Vector2.right;
    void Start()
    {
        targetFinder = GetComponent<TargetFinder>();
        shootTimer = 5f;
    }

    // Update is called once per frame
    void Update()
    {
        target = targetFinder.target;
        shootTimer -= Time.deltaTime;
        if (target != null)
        {
            Vector2? vector = WeaponAimer.GetTrajectory(transform.position, target.transform.position, weapon);

            if (vector.HasValue)
            {
                trajectory = vector.Value;
                LookAtPoint((Vector3)trajectory + transform.position);
            }
            else
            {
                trajectory = Vector2.zero;
            }

            if (shootTimer < 0)
            {
                FireWeapon();
            }
        }


    }

    void FireWeapon()
    {
        shootTimer = weapon.useSpeed;
        weapon.owner = gameObject;
        weapon.Use(transform.position, transform.rotation);
    }

    public void LookAtPoint(Vector3 point)
    {
        Debug.DrawLine(transform.position, point, Color.blue, 2f);
        Vector2 target = (point - transform.position).normalized;
        float targetAngle = Vector2.SignedAngle(relative, target);

        Quaternion rotation = Quaternion.Euler(0, 0, targetAngle);
        transform.right = rotation * relative;

    }
}
