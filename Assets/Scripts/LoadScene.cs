using System.Collections;
using UnityEngine;

public class LoadScene : MonoBehaviour
{
    [SerializeField] private float prewarmDuration = 3f;
    [SerializeField] private float delayAfter = 0.5f;

    [Header("Audio Prewarm")]
    [SerializeField] private AudioSource prewarmSource;
    [SerializeField] private AudioClip[] prewarmClips;

    private void Awake()
    {
        foreach (Transform child in transform)
            child.gameObject.SetActive(false);

        if (prewarmSource != null)
            prewarmSource.volume = 0f;
    }

    private IEnumerator Start()
    {
        StartCoroutine(CycleAudio());

        int count = transform.childCount;
        float timePerObject = count > 0 ? prewarmDuration / count : 0f;

        foreach (Transform child in transform)
        {
            child.gameObject.SetActive(true);
            yield return new WaitForSeconds(timePerObject);
            child.gameObject.SetActive(false);
        }

        yield return new WaitForSeconds(delayAfter);
        GameManager.Instance.GoToGame();
    }

    private IEnumerator CycleAudio()
    {
        if (prewarmSource == null || prewarmClips == null || prewarmClips.Length == 0) yield break;

        float timePerClip = prewarmDuration / prewarmClips.Length;

        foreach (var clip in prewarmClips)
        {
            if (!clip) continue;
            prewarmSource.clip = clip;
            prewarmSource.Play();
            yield return new WaitForSeconds(timePerClip);
            prewarmSource.Stop();
        }
    }
}
