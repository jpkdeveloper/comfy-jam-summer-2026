using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class SpellElementEntry
{
    public Element element = Element.None;
}

[System.Serializable]
public class SpellGridRow
{
    public SpellElementEntry[] cells;

    public SpellGridRow(int width)
    {
        cells = new SpellElementEntry[width];
        for (int i = 0; i < width; i++)
            cells[i] = new SpellElementEntry();
    }
}

public class SpellGrid : MonoBehaviour
{
    public const int width  = 3;
    public const int height = 3;
    public static int Size
    {
        get
        {
            return width * height;
        }
    }

    [Header("Grid Data")]
    [SerializeField] private SpellGridRow[] rows;

    private void Reset() => InitGrid();

    public void InitGrid()
    {
        rows = new SpellGridRow[height];
        for (int y = 0; y < height; y++)
            rows[y] = new SpellGridRow(width);
    }

    public Element GetCell(int x, int y)
    {
        if (!InBounds(x, y)) return Element.None;
        return rows[y].cells[x].element;
    }

    public void SetCell(int x, int y, Element element)
    {
        if (!InBounds(x, y)) return;
        rows[y].cells[x].element = element;
    }

    public void ClearGrid()
    {
        for (int y = 0; y < height; y++)
            for (int x = 0; x < width; x++)
                rows[y].cells[x].element = Element.None;
    }

    public int Width  => width;
    public int Height => height;

    private bool InBounds(int x, int y) =>
        x >= 0 && x < width && y >= 0 && y < height;

    public Spell Resolve()
    {
        Element[] pattern = BuildPattern();
        return SpellRegistry.Instance.Resolve(pattern, width, height);
    }

    private Element[] BuildPattern()
    {
        Element[] pattern = new Element[width * height];
        for (int y = 0; y < height; y++)
            for (int x = 0; x < width; x++)
                pattern[y * width + x] = GetCell(x, y);
        return pattern;
    }
}