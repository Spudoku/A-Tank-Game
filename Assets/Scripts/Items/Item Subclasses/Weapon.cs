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

        Action();
    }

    protected override void Action()
    {
        if (projectile.TryGetComponent<Projectile>(out var proj))
        {
            proj.owner = owner;
        }
        Launch();
        Debug.Log($"[{itemName}] performed the action!");
    }

    protected void Launch()
    {
        GameObject proj = Instantiate(projectile);
        proj.transform.SetPositionAndRotation(launchPoint.position, launchPoint.rotation);
        Rigidbody2D projRB = proj.GetComponent<Rigidbody2D>();
        projRB.AddForce(launchPoint.transform.right.normalized * defaultForce, ForceMode2D.Impulse);
    }
}
