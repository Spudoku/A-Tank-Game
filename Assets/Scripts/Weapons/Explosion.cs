using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Explosion : MonoBehaviour
{
    [SerializeField] private ParticleSystem particles;

    private GameObject owner;

    private DamageableObject.Team team;
    private float blastRadius;
    private float blastForce;
    private float damage;

    private bool heals;
    private bool canDamageOwner;

    private bool hasExploded = false;

    [SerializeField] private float upwardsModifer = 3f;
    [SerializeField] float lifeTime = 0.25f;


    public void Initiate(GameObject owner, float blastRadius, float blastForce, float damage, bool heals, bool canDamageOwner)
    {
        this.owner = owner;
        this.blastRadius = blastRadius;
        this.blastForce = blastForce;
        this.damage = damage;
        this.heals = heals;
        this.canDamageOwner = canDamageOwner;
        CalculateParticleSpeed();
        if (hasExploded)
        {
            return;
        }
        hasExploded = true;
        Debug.Log("[Explosion.Initiate] explosion initiated!");
        StartCoroutine(Explode());
    }

    private IEnumerator Explode()
    {
        Debug.Log("[Explosion.Explode] explosion coroutine has begun!");
        particles.Play();

        Collider2D[] colliders = Physics2D.OverlapCircleAll(transform.position, blastRadius);

        HashSet<Rigidbody2D> usedRBs = new();
        HashSet<DamageableObject> usedDOs = new();

        foreach (Collider2D collider in colliders)
        {
            DamageableObject damageableObject = collider.GetComponentInParent<DamageableObject>();

            // determine which objects should take damage
            if (damageableObject != null)
            {
                // only damage the owner if canDamageOwner == true
                if (owner != null && owner == collider.gameObject && canDamageOwner && !usedDOs.Contains(damageableObject))
                {
                    usedDOs.Add(damageableObject);
                    if (heals)
                    {
                        damageableObject.Heal(damage);
                    }
                    else
                    {
                        damageableObject.Damage(damage);
                    }
                }
                else
                {
                    if (!usedDOs.Contains(damageableObject))
                    {
                        usedDOs.Add(damageableObject);
                        if (heals)
                        {
                            damageableObject.Heal(damage);
                        }
                        else
                        {
                            damageableObject.Damage(damage);
                        }
                    }

                }
            }

            Rigidbody2D collisionRB = collider.gameObject.GetComponentInParent<Rigidbody2D>();
            // apply force
            if (collisionRB != null && !usedRBs.Contains(collisionRB))
            {
                usedRBs.Add(collisionRB);
                AddExplosionForce(collisionRB, collider, blastForce, transform.position, blastRadius, upwardsModifer, ForceMode2D.Impulse);
            }



        }

        Debug.Log($"[Explosion.Explode] waiting for particles to dissapate!");
        yield return new WaitForSeconds(lifeTime);
        Debug.Log($"[Explosion.Explode] destroying explosion object!");
        Destroy(gameObject);
    }

    private void CalculateParticleSpeed()
    {
        var main = particles.main;
        main.startLifetime = new ParticleSystem.MinMaxCurve(0, lifeTime);
        main.startSpeed = new ParticleSystem.MinMaxCurve(0, blastRadius / lifeTime);
    }

    // code from:
    // https://stackoverflow.com/questions/34250868/unity-addexplosionforce-to-2d
    private static void AddExplosionForce(Rigidbody2D rigidBody, Collider2D collider, float explosionForce, Vector2 explosionPosition, float explosionRadius, float upwardsModifier = 0.0f, ForceMode2D mode = ForceMode2D.Force)
    {
        Vector2 explosionDir = collider.ClosestPoint(explosionPosition) - explosionPosition;
        float explosionDistance = explosionDir.magnitude;

        // normalize without computing magnitude again
        if (upwardsModifier == 0f)
        {
            explosionDir /= explosionDistance;
        }
        else
        {
            explosionDir.y += upwardsModifier;
            explosionDir.Normalize();
        }
        Debug.DrawLine(rigidBody.position, rigidBody.position + explosionDir, Color.red, 5f);
        float force = Mathf.Lerp(0, explosionForce, 1 - explosionDistance);
        Debug.Log($"[Explosion.AddExplosionForce] adding explosion force of magnitude {force}  to {rigidBody.name} in direction {explosionDir} (explosionDir magnitude = {explosionDir.magnitude}); explosion distance: {explosionDistance}");
        rigidBody.AddForce(force * explosionDir, mode);
    }


}
