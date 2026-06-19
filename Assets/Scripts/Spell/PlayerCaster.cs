using UnityEngine;

public abstract class Caster : MonoBehaviour
{
    [SerializeField] protected Transform castOrigin;

    public abstract void TryCast();
}

public class PlayerCaster : Caster
{
    [SerializeField] private Animator castingHand;
    [field: SerializeField] public SpellBook SpellBook { get; private set; }
    [field: SerializeField] public SpellGrid SpellGrid { get; private set; }
    [SerializeField] private float castCooldown = 0.5f;
    [SerializeField] private float audioDistance = 20f;

    [Header("Mana")]
    public float MaxMana = 100f;
    public float Mana { get; private set; }
    [SerializeField] private float manaRegen = 2.5f;

    private float _cooldownTimer;
    private static readonly int CastHash = Animator.StringToHash("Cast");

    private void Awake() => Mana = MaxMana;

    private void Update()
    {
        if (_cooldownTimer > 0f)
            _cooldownTimer -= Time.deltaTime;

        if (Mana < MaxMana)
            Mana = Mathf.Min(Mana + manaRegen * Time.deltaTime, MaxMana);
    }

    public bool UseMana(float amount)
    {
        if (Mana < amount) return false;
        Mana -= amount;
        return true;
    }

    public void RestoreMana() => Mana = MaxMana;
    public void RestoreMana(float amount) => Mana = Mathf.Min(Mana + amount, MaxMana);

    public override void TryCast()
    {
        if (_cooldownTimer > 0f) return;
        if (!SpellGrid.TryResolve(out var spell)) return;
        if (!UseMana(spell.ManaCost)) return;

        _cooldownTimer = castCooldown;
        castingHand.SetTrigger(CastHash);
        Spell instance = Instantiate(spell, castOrigin.position, castOrigin.rotation);
        AudioManager.PlayAudio(spell.CastSound, castOrigin.position, audioDistance);
        instance.Init(gameObject);
    }
}
