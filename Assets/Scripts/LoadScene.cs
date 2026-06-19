using System.Collections;
using UnityEngine;

public class LoadScene : MonoBehaviour
{
    [SerializeField] private float delay = 3f;

    private IEnumerator Start()
    {
        yield return new WaitForSeconds(delay);
        GameManager.Instance.GoToGame();
    }
}
