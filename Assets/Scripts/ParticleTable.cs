using System.Collections.Generic;
using UnityEngine;

public enum ParticleType
{
    Chill,
    Burn,
    Freeze,
    Drench,
    Poison,
    Regeneration,
    Feather,
    Fortified,
}

public class ParticleTable : Singleton<ParticleTable>
{
    [SerializeField] private ParticleSystem chillParticles;
    [SerializeField] private ParticleSystem burnParticles;
    [SerializeField] private ParticleSystem freezeParticles;
    [SerializeField] private ParticleSystem drenchParticles;
    [SerializeField] private ParticleSystem poisonParticles;
    [SerializeField] private ParticleSystem regenerationParticles;
    [SerializeField] private ParticleSystem zephyrParticles;
    [SerializeField] private ParticleSystem fortifiedParticles;

    private Dictionary<ParticleType, ParticleSystem> _table;

    protected override void Awake()
    {
        base.Awake();

        _table = new Dictionary<ParticleType, ParticleSystem>
        {
            { ParticleType.Chill,        chillParticles        },
            { ParticleType.Burn,         burnParticles         },
            { ParticleType.Freeze,       freezeParticles       },
            { ParticleType.Drench,       drenchParticles       },
            { ParticleType.Poison,       poisonParticles       },
            { ParticleType.Regeneration, regenerationParticles },
            { ParticleType.Feather,       zephyrParticles       },
            { ParticleType.Fortified,    fortifiedParticles    },
        };
    }

    public ParticleSystem Get(ParticleType type, Transform parent = null)
    {
        if (!_table.TryGetValue(type, out var prefab) || prefab == null) return null;
        return Instantiate(prefab, parent);
    }
}
