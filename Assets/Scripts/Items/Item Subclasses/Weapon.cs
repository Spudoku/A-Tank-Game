using UnityEngine;

[CreateAssetMenu(fileName = "Weapon", menuName = "Scriptable Objects/Weapon")]
public class Weapon : Item
{
    [SerializeField] protected GameObject projectile;
    [SerializeField] protected float defaultForce;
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


    protected void Launch(Vector2 location, Quaternion rotation)
    {
        GameObject proj = Instantiate(projectile, location, rotation);
        Rigidbody2D projRB = proj.GetComponent<Rigidbody2D>();
        projRB.linearVelocity = (launchPoint.transform.right.normalized * defaultForce) / projRB.mass;
        // projRB.AddForce(launchPoint.transform.right.normalized * defaultForce, ForceMode2D.Impulse);
    }
}
