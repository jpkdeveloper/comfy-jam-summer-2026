using System.Collections;
using UnityEngine;
using UnityEngine.Audio;

public class AudioManager : Singleton<AudioManager>
{
    [SerializeField] private AudioMixer mixer;
    [SerializeField] private AudioSource musicSource;

    [Header("Tracks")]
    [SerializeField] private AudioClip mainMenuTrack;
    [SerializeField] private AudioClip introEpilogueTrack;
    [SerializeField] private AudioClip[] levelTracks;

    [SerializeField] private float crossfadeDuration = 1f;

    private Coroutine _crossfade;

    public void SetVolume(float value)
    {
        mixer.SetFloat("MasterVolume", Mathf.Log10(Mathf.Max(value, 0.0001f)) * 20f);
    }

    public void PlayMainMenu() => SwitchTrack(mainMenuTrack);
    public void PlayIntroEpilogue() => SwitchTrack(introEpilogueTrack);
    public void PlayLevel(int index) => SwitchTrack(levelTracks[index % levelTracks.Length]);

    private void SwitchTrack(AudioClip clip)
    {
        if (musicSource.clip == clip) return;
        if (_crossfade != null) StopCoroutine(_crossfade);
        _crossfade = StartCoroutine(Crossfade(clip));
    }

    private IEnumerator Crossfade(AudioClip clip)
    {
        float elapsed = 0f;
        float startVolume = musicSource.volume;

        while (elapsed < crossfadeDuration)
        {
            elapsed += Time.deltaTime;
            musicSource.volume = Mathf.Lerp(startVolume, 0f, elapsed / crossfadeDuration);
            yield return null;
        }

        musicSource.clip = clip;
        musicSource.Play();
        elapsed = 0f;

        while (elapsed < crossfadeDuration)
        {
            elapsed += Time.deltaTime;
            musicSource.volume = Mathf.Lerp(0f, 1f, elapsed / crossfadeDuration);
            yield return null;
        }

        musicSource.volume = 1f;
        _crossfade = null;
    }
}
