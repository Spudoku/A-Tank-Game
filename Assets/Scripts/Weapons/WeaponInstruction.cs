
using UnityEngine;
[System.Serializable]
public class WeaponInstruction
{
    public enum InstructionType
    {
        spawnObject,                // spawn a gameobject at the current location when executed
        useItem                     // use an Item object
        // spawnExplosion
    }



    [SerializeField] private InstructionType type;

    [Header("spawnProjectile")]
    [SerializeField] GameObject objectPrefab;

    [Header("useItem")]
    [SerializeField] Item item;


    private Vector2 position;
    private Quaternion rotation;

    private GameObject owner;

    public bool Execute()
    {
        Debug.Log($"[WeaponInstruction.Execute] instruction of type {type}. Position: {position}, rotation: {rotation}");
        if (type == InstructionType.spawnObject)
        {
            if (objectPrefab == null)
            {
                return false;
            }
            // spawn object
            _ = GameObject.Instantiate(objectPrefab, position, rotation);
        }
        else if (type == InstructionType.useItem)
        {
            if (item == null)
            {

                return false;
            }

            if (item is Weapon weapon)
            {
                weapon.owner = owner;
                weapon.Use(position, rotation);
            }
            else
            {
                item.Use();
            }

        }

        return true;
    }

    public void AssignPositionAndRotation(Vector2 pos, Quaternion rot)
    {
        position = pos;
        rotation = rot;
    }

    public void SetOwner(GameObject newOwner)
    {
        owner = newOwner;
    }

    public InstructionType GetInstructionType()
    {
        return type;
    }
}
