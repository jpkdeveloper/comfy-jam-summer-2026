using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : Singleton<GameManager>
{
    private static class Scenes
    {
        public const string Logo = "LogoScene";
        public const string MainMenu = "MainMenuScene";
        public const string Intro = "IntroScene";
        public const string Load = "LoadScene";
        public const string Game = "GameScene";
        public const string Epilogue = "EpilogueScene";
    }

    [field: SerializeField] public float SceneFadeTime { get; private set; } = 0.5f;
    [SerializeField] private float sceneFadeDuration = 0.5f;

    private WaitForSeconds _fadeDurationWait;

    protected override void Awake()
    {
        base.Awake();
        _fadeDurationWait = new WaitForSeconds(sceneFadeDuration);
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void Start()
    {
        AudioManager.Instance.FadeIn(SceneFadeTime);
        StartCoroutine(ScreenTransition.Instance.TransitionIn(SceneFadeTime));
    }

    private void OnDestroy()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode) { }

    public void GoToMainMenu() => GoTo(Scenes.MainMenu);
    public void GoToIntro() => GoTo(Scenes.Intro);
    public void GoToLoad() => GoTo(Scenes.Load);
    public void GoToGame() => GoTo(Scenes.Game);
    public void GoToEpilogue() => GoTo(Scenes.Epilogue);

    private void GoTo(string target) => StartCoroutine(LoadWithTransition(target));

    private IEnumerator LoadWithTransition(string target)
    {
        AudioManager.Instance.FadeOut(SceneFadeTime);
        yield return ScreenTransition.Instance.TransitionOut(SceneFadeTime);
        yield return _fadeDurationWait;
        yield return SceneManager.LoadSceneAsync(target);
        AudioManager.Instance.FadeIn(SceneFadeTime);
        yield return ScreenTransition.Instance.TransitionIn(SceneFadeTime);
    }
}
