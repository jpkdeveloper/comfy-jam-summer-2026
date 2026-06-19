using UnityEngine;
using UnityEngine.Events;

public class EpilogueTrigger : InteractiveTriggerable
{
    [SerializeField] private int requiredTokens;
    [SerializeField] private Element requiredElements;

    public override string GetInteractionOverrideText()
    {
        var col = PlayerCollectables.Instance;
        bool tokensOk   = col.Tokens >= requiredTokens;
        bool elementsOk = (col.UnlockedElements & requiredElements) == requiredElements;
        return (tokensOk && elementsOk) ? "Press E To Enter" : BuildHint(col);
    }

    private bool _triggered;

    public override void OnInteract(IPlayer interactor)
    {
        if (_triggered) return;

        var col = PlayerCollectables.Instance;
        bool tokensOk   = col.Tokens >= requiredTokens;
        bool elementsOk = (col.UnlockedElements & requiredElements) == requiredElements;

        if (tokensOk && elementsOk)
        {
            _triggered = true;
            PlayerController.Instance.enabled = false;
            GameManager.Instance.GoToEpilogue();
        }
    }

    private const string RainbowElements =
        "<color=#FF0000>E</color><color=#FF6600>l</color><color=#FFFF00>e</color>" +
        "<color=#00CC00>m</color><color=#0088FF>e</color><color=#4B0082>n</color>" +
        "<color=#9400D3>t</color><color=#FF0066>s</color>";

    private const string GoldEmblems =
        "<color=#B8860B>S</color><color=#D4A017>u</color><color=#FFD700>n</color> " +
        "<color=#FFD700>E</color><color=#D4A017>m</color><color=#B8860B>b</color>" +
        "<color=#D4A017>l</color><color=#FFD700>e</color><color=#D4A017>m</color>" +
        "<color=#B8860B>s</color>";

    private string BuildHint(PlayerCollectables col)
    {
        int remaining = Mathf.Max(0, requiredTokens - col.Tokens);
        bool needsElements = (col.UnlockedElements & requiredElements) != requiredElements;

        if (remaining > 0 && needsElements)
            return $"Collect <color=#FFD700>{remaining} more</color> {GoldEmblems} and all {RainbowElements} to enter";

        if (remaining > 0)
            return $"Collect <color=#FFD700>{remaining} more</color> {GoldEmblems} to enter";

        return $"Collect all {RainbowElements} to enter";
    }
}
