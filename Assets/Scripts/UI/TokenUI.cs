using UnityEngine;
using TMPro;

public class TokenUI : MonoBehaviour
{
    [SerializeField] private TMP_Text label;

    private int _lastTokens = -1;

    private void Update()
    {
        if (PlayerCollectables.Instance == null) return;
        int tokens = PlayerCollectables.Instance.Tokens;
        if (tokens == _lastTokens) return;
        _lastTokens = tokens;
        label.text = $"x {tokens}";
    }
}
