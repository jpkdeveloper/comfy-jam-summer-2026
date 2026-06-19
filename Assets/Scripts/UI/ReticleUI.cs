using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class ReticleUI : MonoBehaviour
{
    [SerializeField] private RectTransform _reticle;

    private Coroutine _follow;

    private void Awake() => Cursor.visible = false;

    private void OnEnable()  => PlayerController.OnCraftingChanged += OnCraftingChanged;
    private void OnDisable() => PlayerController.OnCraftingChanged -= OnCraftingChanged;

    private void OnCraftingChanged(bool crafting)
    {
        if (_follow != null) StopCoroutine(_follow);

        if (crafting)
            _follow = StartCoroutine(FollowMouse());
        else
            _reticle.position = transform.position;
    }

    private IEnumerator FollowMouse()
    {
        while (true)
        {
            _reticle.position = (Vector3)Mouse.current.position.ReadValue();
            yield return new WaitForEndOfFrame();
        }
    }
}
