using UnityEngine;

public class PlayerHud : StaticInstance<PlayerHud>
{
    [SerializeField]
    private GameObject _InteractionText;

    private void Start()
    {
        PlayerController.OnInterableSelected += OnInterableSelected;
        PlayerController.OnInterableDeselected += OnInterableDeselected;
        _InteractionText.SetActive(false);
    }

    private void OnDestroy()
    {
        PlayerController.OnInterableSelected -= OnInterableSelected;
        PlayerController.OnInterableDeselected -= OnInterableDeselected;
    }

    void OnInterableSelected(IInteractionHandler target)
    {
        _InteractionText.SetActive(true);
    }

    void OnInterableDeselected()
    {
        _InteractionText.SetActive(false);
    }
}
