#if UNITY_EDITOR
using UnityEngine;
using UnityEditor;

[CustomEditor(typeof(SpellRegistry))]
public class SpellRegistryEditor : Editor
{
    private static readonly Element[] ElementCycle =
    {
        Element.None, Element.Fire, Element.Water, Element.Earth, Element.Air
    };

    private bool _showRecipes = true;

    public override void OnInspectorGUI()
    {
        SpellRegistry registry = (SpellRegistry)target;
        serializedObject.Update();

        _showRecipes = EditorGUILayout.Foldout(_showRecipes, $"Recipes ({registry.Recipes.Count})", true, EditorStyles.foldoutHeader);

        if (_showRecipes)
        {
            EditorGUI.indentLevel++;

            for (int i = 0; i < registry.Recipes.Count; i++)
            {
                SpellRecipe recipe = registry.Recipes[i];
                EditorGUILayout.Space(6);

                using (new EditorGUILayout.VerticalScope(EditorStyles.helpBox))
                {
                    using (new EditorGUILayout.HorizontalScope())
                    {
                        string displayName = recipe.result != null && !string.IsNullOrEmpty(recipe.result.SpellName)
                            ? recipe.result.SpellName
                            : "New Recipe";
                        EditorGUILayout.LabelField(displayName, EditorStyles.boldLabel);

                        if (GUILayout.Button("✕", GUILayout.Width(24)))
                        {
                            Undo.RecordObject(registry, "Remove Recipe");
                            registry.Recipes.RemoveAt(i);
                            EditorUtility.SetDirty(registry);
                            break;
                        }
                    }

                    DrawRecipeGrid(registry, recipe);

                    EditorGUI.BeginChangeCheck();
                    Spell newResult = (Spell)EditorGUILayout.ObjectField(
                        "Result Spell", recipe.result, typeof(Spell), false);
                    if (EditorGUI.EndChangeCheck())
                    {
                        Undo.RecordObject(registry, "Set Recipe Result");
                        recipe.result = newResult;
                        EditorUtility.SetDirty(registry);
                    }
                }
            }

            EditorGUI.indentLevel--;
        }

        EditorGUILayout.Space(8);
        if (GUILayout.Button("+ Add Recipe"))
        {
            Undo.RecordObject(registry, "Add Recipe");
            registry.Recipes.Add(new SpellRecipe { label = "New Recipe" });
            EditorUtility.SetDirty(registry);
        }

        serializedObject.ApplyModifiedProperties();
    }

    private void DrawRecipeGrid(SpellRegistry registry, SpellRecipe recipe)
    {
        if (recipe.pattern == null || recipe.pattern.Length != SpellGrid.Size)
            recipe.pattern = new Element[SpellGrid.Size];

        float cellSize = 36f;
        float spacing  = 3f;

        for (int y = 0; y < SpellGrid.height; y++)
        {
            using (new EditorGUILayout.HorizontalScope())
            {
                GUILayout.FlexibleSpace();

                for (int x = 0; x < SpellGrid.width; x++)
                {
                    int idx = y * SpellGrid.width + x;
                    Element current = recipe.pattern[idx];

                    Color prev = GUI.backgroundColor;
                    GUI.backgroundColor = Tables.Colors[current];

                    GUIStyle style = new GUIStyle(GUI.skin.button)
                    {
                        fontSize    = 10,
                        fontStyle   = FontStyle.Bold,
                        fixedWidth  = cellSize,
                        fixedHeight = cellSize,
                    };

                    string label = current == Element.None ? "·" : current.ToString()[0].ToString();
                    if (GUILayout.Button(label, style))
                    {
                        Undo.RecordObject(registry, "Edit Recipe Pattern");
                        recipe.pattern[idx] = CycleElement(current);
                        EditorUtility.SetDirty(registry);
                    }

                    GUI.backgroundColor = prev;
                    GUILayout.Space(spacing);
                }

                GUILayout.FlexibleSpace();
            }

            GUILayout.Space(spacing);
        }
    }

    private static Element CycleElement(Element current)
    {
        int idx = System.Array.IndexOf(ElementCycle, current);
        return ElementCycle[(idx + 1) % ElementCycle.Length];
    }
}

#endif
