using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class SpellRecipe
{
    public string label;
    public Element[] pattern;
    public Spell result;

    public SpellRecipe()
    {
        pattern = new Element[SpellGrid.width * SpellGrid.height];
    }

    public bool Matches(Element[] candidate, int w, int h)
    {
        if (w != SpellGrid.width || h != SpellGrid.height) return false;
        if (candidate.Length != pattern.Length) return false;

        for (int i = 0; i < pattern.Length; i++)
            if (candidate[i] != pattern[i]) return false;

        return true;
    }
}

public class SpellRegistry : Singleton<SpellRegistry>
{
    [SerializeField] private List<SpellRecipe> recipes = new();

    public Spell Resolve(Element[] pattern, int width, int height)
    {
        foreach (SpellRecipe recipe in recipes)
            if (recipe.Matches(pattern, width, height))
                return recipe.result;

        return null;
    }

    public List<SpellRecipe> Recipes => recipes;
}