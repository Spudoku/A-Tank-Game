using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Explosion : MonoBehaviour
{
    [SerializeField] private ParticleSystem particles;

    private GameObject owner;
    private float blastRadius;
    private float damage;

    private bool heals;

    private bool hasExploded = false;

    List<DamageableObject> targets = new List<DamageableObject>();

    public void Initiate(GameObject owner, float blastRadius, float damage, bool heals)
    {
        this.owner = owner;
        this.blastRadius = blastRadius;
        this.damage = damage;
        this.heals = heals;
        if (hasExploded)
        {
            return;
        }
        hasExploded = true;
        Explode();
    }

    private IEnumerator Explode()
    {

        particles.Play();

        Collider2D[] colliders = Physics2D.OverlapCircleAll(transform.position, blastRadius);
        foreach (Collider2D collider in colliders)
        {
            if (owner != null && collider.gameObject != owner && collider.gameObject.TryGetComponent<DamageableObject>(out var damageableObject))
            {
                targets.Add(damageableObject);
            }
        }

        foreach (DamageableObject target in targets)
        {
            if (heals)
            {
                target.Heal(damage);
            }
            else
            {
                target.Damage(damage);
            }
        }

        while (particles.particleCount > 0)
        {
            yield return null;
        }
    }
}
