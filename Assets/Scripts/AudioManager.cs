using System.Collections;
using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class AudioManager : Singleton<AudioManager>
{
    private AudioSource _music;

    [Header("Tracks")]
    [SerializeField] private AudioClip mainMenuTrack;
    [SerializeField] private AudioClip introTrack;
    [SerializeField] private AudioClip epilogueTrack;
    [SerializeField] private AudioClip[] levelTracks;

    [SerializeField] private float zoneCrossfadeDuration = 1f;

    private Coroutine _fade;
    private Coroutine _crossfade;

    protected override void Awake()
    {
        base.Awake();
        _music = GetComponent<AudioSource>();
    }

    public void SetVolume(float value) => AudioListener.volume = value;

    public void PrepareMainMenu() => PrepareTrack(mainMenuTrack);
    public void PrepareIntro() => PrepareTrack(introTrack);
    public void PrepareEpilogue() => PrepareTrack(epilogueTrack);
    public void PrepareLevel(int index) => PrepareTrack(levelTracks[index % levelTracks.Length]);

    public void FadeIn(float duration)
    {
        if (_fade != null) StopCoroutine(_fade);
        _fade = StartCoroutine(FadeTo(1f, duration));
    }

    public void FadeOut(float duration)
    {
        if (_fade != null) StopCoroutine(_fade);
        _fade = StartCoroutine(FadeTo(0f, duration));
    }

    public void CrossfadeToLevel(int index)
    {
        var clip = levelTracks[index % levelTracks.Length];
        if (_music.clip == clip) return;
        if (_crossfade != null) StopCoroutine(_crossfade);
        _crossfade = StartCoroutine(Crossfade(clip));
    }

    private void PrepareTrack(AudioClip clip)
    {
        if (_crossfade != null) { StopCoroutine(_crossfade); _crossfade = null; }
        if (_fade != null) { StopCoroutine(_fade); _fade = null; }
        _music.clip = clip;
        _music.volume = 0f;
        _music.Play();
    }

    private IEnumerator FadeTo(float target, float duration)
    {
        float elapsed = 0f;
        float start = _music.volume;
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            _music.volume = Mathf.Lerp(start, target, elapsed / duration);
            yield return null;
        }
        _music.volume = target;
        if (target == 0f) _music.Stop();
        _fade = null;
    }

    private IEnumerator Crossfade(AudioClip clip)
    {
        float elapsed = 0f;
        float startVolume = _music.volume;
        while (elapsed < zoneCrossfadeDuration)
        {
            elapsed += Time.deltaTime;
            _music.volume = Mathf.Lerp(startVolume, 0f, elapsed / zoneCrossfadeDuration);
            yield return null;
        }
        _music.clip = clip;
        _music.Play();
        elapsed = 0f;
        while (elapsed < zoneCrossfadeDuration)
        {
            elapsed += Time.deltaTime;
            _music.volume = Mathf.Lerp(0f, 1f, elapsed / zoneCrossfadeDuration);
            yield return null;
        }
        _music.volume = 1f;
        _crossfade = null;
    }
}
