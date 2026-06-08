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
