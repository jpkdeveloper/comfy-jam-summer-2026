using System.Collections.Generic;
using UnityEngine;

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
