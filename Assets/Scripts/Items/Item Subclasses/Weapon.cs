using UnityEngine;

[CreateAssetMenu(fileName = "Weapon", menuName = "Scriptable Objects/Weapon")]
public class Weapon : Item
{
    [SerializeField] protected GameObject projectile;
    [SerializeField] protected float defaultForce;
    public Transform launchPoint;

    public override void Use()
    {

        Action();
    }

    protected override void Action()
    {

        Launch();
        Debug.Log($"[{itemName}] performed the action!");
    }

    protected void Launch()
    {
        GameObject proj = Instantiate(projectile);
        proj.transform.SetPositionAndRotation(launchPoint.position, launchPoint.rotation);
    }
}
