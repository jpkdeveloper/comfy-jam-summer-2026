using UnityEngine;
using UnityEngine.UI;

public class OptionsPanel : MonoBehaviour
{
    [SerializeField] private Slider volumeSlider;
    [SerializeField] private Slider sensitivitySlider;

    private void OnEnable()
    {
        volumeSlider.value = PlayerPrefs.GetFloat("volume", 1f);

        if(OptionsManager.Instance)
            sensitivitySlider.value = OptionsManager.Instance.Sensitivity;
    }

    public void OnVolumeChanged(float value) => OptionsManager.Instance?.SetVolume(value);

    public void OnSensitivityChanged(float value) => OptionsManager.Instance?.SetSensitivity(value);
}
