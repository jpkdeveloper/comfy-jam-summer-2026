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
    public event Action OnDamage;

    private bool _canTakeDamage = true;

    public void ApplyHeal(int amount)
    {
        Health = Mathf.Min(Health + amount, MaxHealth);
    }

    public virtual void ApplyDamage(int damage, Vector3 knockbackDir)
    {
        if (IsDead || !_canTakeDamage) return;
        StartCoroutine(IFrameCD());
        Health -= damage;
        OnDamage?.Invoke();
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
