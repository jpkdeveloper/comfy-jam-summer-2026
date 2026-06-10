using System.Collections.Generic;
using UnityEngine;

[System.Flags]
public enum Element
{
    None  = 0,
    Fire  = 1 << 0,
    Water = 1 << 1,
    Earth = 1 << 2,
    Air   = 1 << 3,
}

[System.Flags]
public enum TriggerFlags
{
    None       = 0,
    Burn       = 1 << 0,
    Douse      = 1 << 1,
    Shatter    = 1 << 2,
    Freeze     = 1 << 3,
    Drench     = 1 << 4,
    Force      = 1 << 5,
    Illuminate = 1 << 6,
    Weighted   = 1 << 7,
    Grow       = 1 << 8,
}

public static class Tables
{
    public static readonly Dictionary<Element, Color> Colors = new()
    {
        { Element.None,  Color.grey  },
        { Element.Fire,  Color.red   },
        { Element.Water, Color.blue  },
        { Element.Earth, Color.green },
        { Element.Air,   Color.cyan  },
    };
}
