using UnityEngine;

public class EndScene : MonoBehaviour
{
    private bool _returning;

    public void ReturnToMainMenu()
    {
        if (_returning) return;
        _returning = true;
        GameManager.Instance?.GoToMainMenu();
    }
}
