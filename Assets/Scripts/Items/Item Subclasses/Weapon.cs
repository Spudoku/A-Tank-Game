using UnityEngine;

[CreateAssetMenu(fileName = "Weapon", menuName = "Scriptable Objects/Weapon")]
public class Weapon : Item
{
    [SerializeField] protected GameObject projectile;
    [SerializeField] protected float defaultForce;
    [SerializeField] protected float angleVariance;
    public Transform launchPoint;
    public GameObject owner;



    public override void Use()
    {
        if (projectile.TryGetComponent<Projectile>(out var proj))
        {
            proj.owner = owner;
        }
        if (launchPoint != null)
        {
            Launch(launchPoint.position, launchPoint.rotation);
        }
        else
        {
            Debug.Log($"[Weapon.Use] no launchPoint found.");
            Launch(new(), Quaternion.identity);
        }

    }

    public override void Use(Vector2 location, Quaternion rotation)
    {
        if (projectile.TryGetComponent<Projectile>(out var proj))
        {
            proj.owner = owner;
        }


        Launch(location, rotation);
        Debug.Log($"[{itemName}] performed the action!");
    }


    protected virtual void Launch(Vector2 location, Quaternion rotation)
    {
        Quaternion variedRotation = rotation * Quaternion.AngleAxis(Random.Range(-angleVariance, angleVariance), Vector3.forward);
        GameObject proj = Instantiate(projectile, location, variedRotation);
        Rigidbody2D projRB = proj.GetComponent<Rigidbody2D>();
        projRB.linearVelocity = (proj.transform.right.normalized * defaultForce) / projRB.mass;
    }
}
