using UnityEngine;

public class IntroScene : MonoBehaviour
{
    [SerializeField] private StoryText storyText;

    private void Start()
    {
        AudioManager.Instance.PrepareIntro();
        storyText.OnComplete += OnIntroComplete;
        storyText.Play();
    }

    private void OnDestroy()
    {
        storyText.OnComplete -= OnIntroComplete;
    }

    private void OnIntroComplete() => GameManager.Instance.GoToGame();
}
