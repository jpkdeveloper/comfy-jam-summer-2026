using UnityEngine;

public class SpellGridRow
{
    public Element[] cells;

    public SpellGridRow()
    {
        cells = new Element[SpellGrid.width];
    }
}

public class SpellGrid : MonoBehaviour
{
    public const int width  = 3;
    public const int height = 3;
    public const int Size   = width * height;

    private SpellGridRow[] rows;

    private void Awake() => InitGrid();

    private void InitGrid()
    {
        rows = new SpellGridRow[height];
        for (int y = 0; y < height; y++)
            rows[y] = new SpellGridRow();
    }

    public Element GetCell(int x, int y)
    {
        if (!InBounds(x, y)) return Element.None;
        return rows[y].cells[x];
    }

    public void SetCell(int x, int y, Element element)
    {
        if (!InBounds(x, y)) return;
        rows[y].cells[x] = element;
    }

    public void ClearGrid()
    {
        for (int y = 0; y < height; y++)
            for (int x = 0; x < width; x++)
                rows[y].cells[x] = Element.None;
    }

    private bool InBounds(int x, int y) =>
        x >= 0 && x < width && y >= 0 && y < height;

    public bool TryResolve(out Spell spell)
    {
        spell = SpellRegistry.Instance.Resolve(BuildPattern(), width, height);
        return spell != null;
    }

    private Element[] BuildPattern()
    {
        Element[] pattern = new Element[Size];
        for (int y = 0; y < height; y++)
            for (int x = 0; x < width; x++)
                pattern[y * width + x] = GetCell(x, y);
        return pattern;
    }
}
