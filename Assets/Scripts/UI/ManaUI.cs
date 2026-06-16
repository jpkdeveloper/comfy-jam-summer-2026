using UnityEngine;
using UnityEngine.UI;

public class ManaUI : MonoBehaviour
{
    [SerializeField] private PlayerCaster playerCaster;
    [SerializeField] private Image fill;
    [SerializeField] private float lerpSpeed = 5f;

    private void Update()
    {
        float target = playerCaster.Mana / playerCaster.MaxMana;
        fill.fillAmount = Mathf.Lerp(fill.fillAmount, target, lerpSpeed * Time.deltaTime);
    }
}
