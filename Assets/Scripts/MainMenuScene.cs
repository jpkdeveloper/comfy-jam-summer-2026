using UnityEngine;

public class MainMenuScene : MonoBehaviour
{
    [SerializeField] private MainPanel mainPanel;
    [SerializeField] private OptionsPanel optionsPanel;

    private void Awake()
    {
        AudioManager.Instance?.PrepareMainMenu();
    }

    private void Start()
    {
        mainPanel.gameObject.SetActive(true);
        optionsPanel.gameObject.SetActive(false);
    }

    public void OnStart() => GameManager.Instance?.GoToIntro();

    public void OnOptions()
    {
        mainPanel.gameObject.SetActive(false);
        optionsPanel.gameObject.SetActive(true);
    }

    public void OnBack()
    {
        optionsPanel.gameObject.SetActive(false);
        mainPanel.gameObject.SetActive(true);
    }
}
