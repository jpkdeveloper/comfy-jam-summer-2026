using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class AmbientSound : MonoBehaviour
{
    private AudioSource _source;

    private void Awake() => _source = GetComponent<AudioSource>();

    private void Start()
    {
        _source.volume *= OptionsManager.Instance ? OptionsManager.Instance.GetVolume() : 1f;
        _source.Play();
    }
}
