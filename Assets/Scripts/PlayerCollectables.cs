using System;
using UnityEngine;

public class PlayerCollectables : StaticInstance<PlayerCollectables>
{
    public static event Action<Element> OnElementUnlocked;

    [SerializeField] private Element startingElements;

    public int Tokens { get; private set; }
    public Element UnlockedElements { get; private set; }

    protected override void Awake()
    {
        base.Awake();
        if (startingElements != Element.None)
            UnlockElement(startingElements);
    }

    private void OnValidate()
    {
        if (!Application.isPlaying) return;
        UnlockElement(startingElements);
    }

    public void AddToken() => Tokens++;

    public bool HasElement(Element element) => (UnlockedElements & element) != Element.None;

    public void UnlockElement(Element element)
    {
        Element incoming = element & ~UnlockedElements;
        if (incoming == Element.None) return;
        UnlockedElements |= incoming;
        OnElementUnlocked?.Invoke(incoming);
    }
}
