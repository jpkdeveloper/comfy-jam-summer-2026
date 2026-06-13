using System.Collections;
using UnityEngine;

public class LogoScene : MonoBehaviour
{
    [SerializeField] private float duration = 3f;

    private void Start() => StartCoroutine(Show());

    private IEnumerator Show()
    {
        yield return new WaitForSeconds(duration);
        GameManager.Instance.GoToMainMenu();
    }
}
