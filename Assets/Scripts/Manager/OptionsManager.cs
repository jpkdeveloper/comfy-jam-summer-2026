using UnityEngine;

public class OptionsManager : Singleton<OptionsManager>
{
    private const string VolumeKey = "volume";
    private const string SensitivityKey = "sensitivity";

    public float Sensitivity { get; private set; }

    protected override void Awake()
    {
        base.Awake();
        Sensitivity = PlayerPrefs.GetFloat(SensitivityKey, 10f);
    }

    private void Start()
    {
        AudioManager.Instance.SetVolume(PlayerPrefs.GetFloat(VolumeKey, 1f));
    }

    public void SetVolume(float value)
    {
        PlayerPrefs.SetFloat(VolumeKey, value);
        AudioManager.Instance.SetVolume(value);
    }

    public float GetVolume()
    {
        return PlayerPrefs.GetFloat(VolumeKey, 1f);
    }


    public void SetSensitivity(float value)
    {
        Sensitivity = value;
        PlayerPrefs.SetFloat(SensitivityKey, value);
    }

}
