using UnityEngine;

public class EndScene : MonoBehaviour
{
    public void ReturnToMainMenu()
    {
        GameManager.Instance?.GoToMainMenu();
    }
}
