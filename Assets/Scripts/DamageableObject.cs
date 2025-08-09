using System.Collections;
using NUnit.Framework;
using UnityEngine;

public class DamageableObject : MonoBehaviour
{
    public float MaxHealth { get; private set; }
    public float CurHealth { get; private set; }


    public void Damage(float amount)
    {
        ChangeHp(-Mathf.Abs(amount));
    }

    public void Heal(float amount)
    {
        ChangeHp(Mathf.Abs(amount));
    }

    protected void ChangeHp(float amount)
    {
        CurHealth += amount;

        if (CurHealth > MaxHealth)
        {
            CurHealth = MaxHealth;
        }
        else if (CurHealth <= 0f)
        {
            StartCoroutine(Die());
        }
    }

    protected IEnumerator Die()
    {
        yield return null;

        Component[] components = GetComponents<Component>();
        foreach (Component component in components)
        {
            if (component is MonoBehaviour mono && component != this)
            {
                mono.enabled = false;
            }
        }

        // now can play death effects safely

        Despawn();
    }

    // no fancy effects
    public void Despawn()
    {
        Destroy(gameObject);
    }
}
