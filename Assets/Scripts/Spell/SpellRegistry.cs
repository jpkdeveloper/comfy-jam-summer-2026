using System.Collections.Generic;
using UnityEngine;

public class SpellRegistry : Singleton<SpellRegistry>
{
    [SerializeField] private List<Spell> spells = new();

    public Spell Resolve(Element[] pattern)
    {
        foreach (var spell in spells)
            if (spell.MatchesRecipe(pattern))
                return spell;
        return null;
    }

#if UNITY_EDITOR
    private void OnValidate()
    {
        for (int i = 0; i < spells.Count; i++)
        {
            if (spells[i] == null) continue;
            for (int j = i + 1; j < spells.Count; j++)
            {
                if (spells[j] == null) continue;
                if (!spells[i].HasSameRecipeAs(spells[j])) continue;

                Debug.LogWarning($"SpellRegistry: '{spells[j].SpellName}' has the same recipe as '{spells[i].SpellName}' and was not added.", this);
                spells.RemoveAt(j);
                j--;
            }
        }
    }
#endif
}
