using System.Collections.Generic;
using UnityEngine;

public class StatusEffectHandler : MonoBehaviour
{
    public StatusEffectTypes ActiveFlags { get; private set; }
    public float SpeedMultiplier { get; private set; } = 1f;
    public float JumpMultiplier { get; private set; } = 1f;

    private readonly List<StatusEffect> _active = new();
    private readonly List<float> _speedMultipliers = new();
    private readonly List<float> _jumpMultipliers = new();

    public void Add(StatusEffect effect)
    {
        if (effect.ShouldCancel(this)) return;

        foreach (var active in _active)
        {
            if (active.Type != effect.Type) continue;
            if (active.CanRefresh) active.Refresh();
            return;
        }

        _active.Add(effect);
        RebuildFlags();
        effect.Apply();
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

    public void Clear()
    {
        for (int i = _active.Count - 1; i >= 0; i--)
            _active[i].Remove(instant: true);
        _active.Clear();
        _speedMultipliers.Clear();
        _jumpMultipliers.Clear();
        RebuildFlags();
        RebuildSpeedMultiplier();
        RebuildJumpMultiplier();
    }

    public bool Has(StatusEffectTypes type) => (ActiveFlags & type) != 0;

    public void AddSpeedMultiplier(float multiplier)
    {
        _speedMultipliers.Add(multiplier);
        RebuildSpeedMultiplier();
    }

    public void RemoveSpeedMultiplier(float multiplier)
    {
        _speedMultipliers.Remove(multiplier);
        RebuildSpeedMultiplier();
    }

    public void AddJumpMultiplier(float multiplier)
    {
        _jumpMultipliers.Add(multiplier);
        RebuildJumpMultiplier();
    }

    public void RemoveJumpMultiplier(float multiplier)
    {
        _jumpMultipliers.Remove(multiplier);
        RebuildJumpMultiplier();
    }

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

    private void RebuildSpeedMultiplier()
    {
        SpeedMultiplier = 1f;
        foreach (var m in _speedMultipliers)
            SpeedMultiplier *= m;
    }

    private void RebuildJumpMultiplier()
    {
        JumpMultiplier = 1f;
        foreach (var m in _jumpMultipliers)
            JumpMultiplier *= m;
    }
}
