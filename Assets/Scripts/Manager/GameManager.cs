using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : Singleton<GameManager>
{
    private static class Scenes
    {
        public const string Logo     = "LogoScene";
        public const string MainMenu = "MainMenuScene";
        public const string Intro    = "IntroScene";
        public const string Load     = "LoadScene";
        public const string Game     = "GameScene";
        public const string Epilogue = "EpilogueScene";
    }

    [SerializeField] private float fadeTime     = 0.5f;
    [SerializeField] private float holdLogo     = 3f;
    [SerializeField] private float holdMainMenu = 3f;
    [SerializeField] private float holdIntro    = 0f;
    [SerializeField] private float holdLoad     = 0f;
    [SerializeField] private float holdGame     = 5f;
    [SerializeField] private float holdEpilogue = 0f;

    protected override void Awake()
    {
        base.Awake();
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void Start()
    {
        AudioManager.Instance.FadeIn(fadeTime);
        StartCoroutine(ScreenTransition.Instance.TransitionIn(fadeTime));
    }

    private void OnDestroy() => SceneManager.sceneLoaded -= OnSceneLoaded;

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode) { }

    public void GoToMainMenu() => GoTo(Scenes.MainMenu);
    public void GoToIntro()    => GoTo(Scenes.Intro);
    public void GoToLoad()     => GoTo(Scenes.Load);
    public void GoToGame()     => GoTo(Scenes.Game);
    public void GoToEpilogue() => GoTo(Scenes.Epilogue);

    private void GoTo(string target) => StartCoroutine(LoadWithTransition(target));

    private float GetHold(string scene) => scene switch
    {
        Scenes.Logo     => holdLogo,
        Scenes.MainMenu => holdMainMenu,
        Scenes.Intro    => holdIntro,
        Scenes.Load     => holdLoad,
        Scenes.Game     => holdGame,
        Scenes.Epilogue => holdEpilogue,
        _               => 0f
    };

    private IEnumerator LoadWithTransition(string target)
    {
        AudioManager.Instance.FadeOut(fadeTime);
        yield return ScreenTransition.Instance.TransitionOut(fadeTime);
        yield return SceneManager.LoadSceneAsync(target);
        yield return new WaitForSeconds(GetHold(target));
        AudioManager.Instance.FadeIn(fadeTime);
        yield return ScreenTransition.Instance.TransitionIn(fadeTime);
    }
}
