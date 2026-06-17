using System;
using System.Collections;
using UnityEngine;

public class EntityHealth : MonoBehaviour
{
    [Header("Attributes")]
    public int MaxHealth = 10;
    public int Health = 10;
    public float Defense { get; set; } = 0f;

    [Header("Entity")]
    public float IFrame = 0.05f;

    public bool IsDead { get; protected set; }

    public event Action OnDeath;

    private bool _canTakeDamage = true;

    public void ApplyHeal(float amount)
    {
        Health = Mathf.Min(Health + Mathf.RoundToInt(amount), MaxHealth);
    }

    public virtual void ApplyDamage(float damage, Vector3 knockbackDir)
    {
        if (IsDead || !_canTakeDamage) return;
        StartCoroutine(IFrameCD());
        Health -= (int)(damage * (1f - Defense));
        if (Health <= 0) Die();
    }

    public virtual void Respawn()
    {
        IsDead = false;
        Health = MaxHealth;
    }

    protected virtual void Die()
    {
        IsDead = true;
        OnDeath?.Invoke();
    }

    private IEnumerator IFrameCD()
    {
        _canTakeDamage = false;
        yield return new WaitForSeconds(IFrame);
        _canTakeDamage = true;
    }
}
