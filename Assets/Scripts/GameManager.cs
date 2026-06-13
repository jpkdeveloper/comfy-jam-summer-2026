using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : Singleton<GameManager>
{
    private static class Scenes
    {
        public const string MainMenu = "MainMenuScene";
        public const string Load = "LoadScene";
        public const string Intro = "IntroScene";
        public const string Game = "GameScene";
        public const string Epilogue = "EpilogueScene";
    }

    private Vector3? _checkpoint;

    protected override void Awake()
    {
        base.Awake();
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDestroy()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (scene.name != Scenes.Game) return;

        var player = FindFirstObjectByType<PlayerController>();
        if (player == null) return;

        if (_checkpoint.HasValue)
            player.Teleport(_checkpoint.Value);
    }

    public void GoToMainMenu() => GoTo(Scenes.MainMenu);
    public void GoToIntro() => GoTo(Scenes.Intro);
    public void GoToGame() => GoTo(Scenes.Game);
    public void GoToEpilogue() => GoTo(Scenes.Epilogue);

    private void GoTo(string target) => StartCoroutine(LoadWithTransition(target));

    private IEnumerator LoadWithTransition(string target)
    {
        yield return ScreenTransition.Instance.TransitionOut();
        yield return SceneManager.LoadSceneAsync(Scenes.Load);
        yield return SceneManager.LoadSceneAsync(target);
        yield return ScreenTransition.Instance.TransitionIn();
    }
}
