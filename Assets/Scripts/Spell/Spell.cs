using System.Collections.Generic;
using UnityEngine;

public abstract class Spell : MonoBehaviour
{
    [field: SerializeField] public string SpellName { get; private set; }
    [field: SerializeField] [TextArea] public string Description { get; private set; }
    [field: SerializeField] public Sprite Icon { get; private set; }
    [field: SerializeField] public float Duration { get; private set; }
    [field: SerializeField] public float ManaCost { get; private set; }
    [SerializeField][HideInInspector] private Element[] _recipe = new Element[SpellGrid.Size];

    [field: SerializeField] public AudioClip CastSound;

    public IReadOnlyList<Element> Recipe => _recipe;

    private float _elapsed;
    public float RemainingDuration => Mathf.Max(0f, Duration - _elapsed);

    public bool MatchesRecipe(Element[] candidate)
    {
        if (candidate.Length != _recipe.Length) return false;
        for (int i = 0; i < _recipe.Length; i++)
            if (candidate[i] != _recipe[i]) return false;
        return true;
    }

    public bool HasSameRecipeAs(Spell other) => other.MatchesRecipe(_recipe);

    public abstract void Init(GameObject source);

    private void Update()
    {
        if (Duration > 0f)
        {
            _elapsed += Time.deltaTime;
            if (_elapsed >= Duration)
            {
                OnSpellEnd();
                Destroy(gameObject);
                return;
            }
        }

        OnUpdate(Time.deltaTime);
    }

    protected virtual void OnUpdate(float dt) { }
    protected virtual void OnSpellEnd() { }
}
