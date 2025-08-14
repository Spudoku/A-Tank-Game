using System.Collections;
using UnityEngine;

public class DamageableObject : MonoBehaviour
{
    public enum Team
    {
        player,
        enemy,
        empty
    }

    public Team team = Team.empty;
    public float MaxHealth = 1;
    public float CurHealth;

    void Awake()
    {
        if (MaxHealth < 1)
        {
            MaxHealth = 1;
        }
        CurHealth = MaxHealth;
    }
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
        // Debug.Log($"[DamageableObject.ChangeHP] {gameObject} now has {CurHealth} HP!");
        if (CurHealth > MaxHealth)
        {
            CurHealth = MaxHealth;
        }
        else if (CurHealth <= 0f)
        {
            StartCoroutine(Die());
        }
    }

    protected virtual IEnumerator Die()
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
