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

    [SerializeField] float lifeTime = 0.25f;


    public void Initiate(GameObject owner, float blastRadius, float damage, bool heals)
    {
        this.owner = owner;
        this.blastRadius = blastRadius;
        this.damage = damage;
        this.heals = heals;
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
        foreach (Collider2D collider in colliders)
        {
            if (!(owner != null && collider.gameObject == owner) && collider.gameObject.TryGetComponent<DamageableObject>(out var damageableObject))
            {
                Debug.Log($"[Explosion.Explode] targeting object {collider.gameObject}!");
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
}
