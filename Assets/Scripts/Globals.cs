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
public enum CatalystTriggerFlags
{
    None       = 0,
    Burn       = 1 << 0,
    Douse      = 1 << 1,
    Irrigate   = 1 << 2,
    Shatter    = 1 << 3,
    Freeze     = 1 << 4,
    Drench     = 1 << 5,
    Force      = 1 << 6,
    Illuminate = 1 << 7,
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
