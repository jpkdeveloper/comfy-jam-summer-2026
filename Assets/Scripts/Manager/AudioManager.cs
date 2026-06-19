using System.Collections;
using System.Collections.Generic;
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

    [Header("Level Playlist")]
    [SerializeField] private Vector2 intermissionRange = new Vector2(120f, 180f);
    [SerializeField] private float playlistFadeIn = 2f;

    private Coroutine _fade;
    private Coroutine _crossfade;
    private Coroutine _playlist;
    private int _playlistIndex;


    [SerializeField]
    private int _audioChannel = 24;

    [SerializeField]
    private List<AudioSource> _channels = new List<AudioSource>();

    protected override void Awake()
    {
        base.Awake();
        _music = GetComponent<AudioSource>();

        for (int i = 0; i < _audioChannel; i++)
        {
            var channel = new GameObject("Channel " + i.ToString());
            channel.transform.parent = this.transform;
            _channels.Add(channel.AddComponent<AudioSource>());
        }
    }

    public void SetVolume(float value) => AudioListener.volume = value;


    public void PrepareMainMenu() => PrepareTrack(mainMenuTrack);
    public void PrepareIntro() => PrepareTrack(introTrack);
    public void PrepareEpilogue() => PrepareTrack(epilogueTrack);
    public void PrepareLevel(int index) => PrepareTrack(levelTracks[index % levelTracks.Length]);

    public void FadeIn(float duration)
    {
        if (_fade != null) StopCoroutine(_fade);

        //float vol = OptionsManager.Instance ? OptionsManager.Instance.GetVolume() : 1f;
        _fade = StartCoroutine(FadeTo(0.5f, duration));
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

    public void StartLevelPlaylist()
    {
        if (levelTracks == null || levelTracks.Length == 0) return;
        if (_playlist != null) StopCoroutine(_playlist);
        _playlistIndex = 0;
        _playlist = StartCoroutine(PlaylistLoop());
    }

    public void StopLevelPlaylist()
    {
        if (_playlist == null) return;
        StopCoroutine(_playlist);
        _playlist = null;
        FadeOut(1f);
    }

    private IEnumerator PlaylistLoop()
    {
        while (true)
        {
            AudioClip clip = levelTracks[_playlistIndex % levelTracks.Length];
            _music.clip = clip;
            _music.loop = false;
            _music.volume = 0f;
            _music.Play();
            FadeIn(playlistFadeIn);

            yield return new WaitForSeconds(clip.length);

            float wait = Random.Range(intermissionRange.x, intermissionRange.y);
            yield return new WaitForSeconds(wait);

            _playlistIndex = (_playlistIndex + 1) % levelTracks.Length;
        }
    }

    private void PrepareTrack(AudioClip clip)
    {
        if (_playlist != null) { StopCoroutine(_playlist); _playlist = null; }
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


    private bool PlayAudioInternal(AudioClip clip, float volume = 1f)
    {
        return PlayAtPosition(clip, Vector3.zero, false, 0f, volume);
    }

    private bool PlayAudioInternal(AudioClip clip, Vector3 position, float maxDistance, float volume = 1f)
    {
        if (AudioListenerInstance.Instance != null && Vector3.Distance(AudioListenerInstance.Instance.transform.position, position) > maxDistance)
            return false;
        return PlayAtPosition(clip, position, true, maxDistance, volume);
    }

    private bool PlayAtPosition(AudioClip clip, Vector3 position, bool spatial, float maxDistance, float volume)
    {
        foreach (var channel in _channels)
        {
            if (channel.isPlaying) continue;
            float vol = OptionsManager.Instance ? OptionsManager.Instance.GetVolume() : 1f;
            channel.volume = vol * volume;
            channel.clip = clip;
            channel.spatialBlend = spatial ? 1f : 0f;
            channel.maxDistance = spatial ? maxDistance : 500f;
            if (spatial) channel.transform.position = position;
            channel.Play();
            return true;
        }
        return false;
    }

    public static void PlayAudio(AudioClip clip, float volume = 1f)
    {
        if (Instance != null) Instance.PlayAudioInternal(clip, volume);
    }

    public static void PlayAudio(AudioClip clip, Vector3 position, float maxDistance, float volume = 1f)
    {
        if (Instance != null) Instance.PlayAudioInternal(clip, position, maxDistance, volume);
    }
}
