using System.Collections.Generic;
using UnityEngine;

public class StatusEffectManager : MonoBehaviour
{
    public StatusEffectTypes ActiveFlags { get; private set; }

    private readonly List<StatusEffect> _active = new();

    public void Add(StatusEffect effect)
    {
        _active.Add(effect);
        RebuildFlags();
        effect.Apply();
        RebuildFlags();
    }

    public void Remove(StatusEffectTypes type)
    {
        for (int i = _active.Count - 1; i >= 0; i--)
        {
            if (_active[i].Type != type) continue;
            _active[i].Remove();
            _active.RemoveAt(i);
        }
        RebuildFlags();
    }

    public bool Has(StatusEffectTypes type) => (ActiveFlags & type) != 0;

    private void Update()
    {
        for (int i = _active.Count - 1; i >= 0; i--)
        {
            if (!_active[i].Tick(Time.deltaTime)) continue;
            _active[i].Remove();
            _active.RemoveAt(i);
        }
        RebuildFlags();
    }

    private void RebuildFlags()
    {
        ActiveFlags = StatusEffectTypes.None;
        foreach (var e in _active)
            ActiveFlags |= e.Type;
    }
}
