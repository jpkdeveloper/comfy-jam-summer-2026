using UnityEngine;
using UnityEngine.UI;

public class MainPanel : MonoBehaviour 
{
    public AudioClip SelectionSound;
    public AudioClip ClickSound;
    public AudioClip StartSound;

    public void PlaySelectionSound()
    {
        AudioManager.PlayAudio(SelectionSound, 0.5f);
    }

    public void PlayClickSound()
    {
        AudioManager.PlayAudio(ClickSound, 0.5f);
    }


    public void PlayStartSound()
    {
        AudioManager.PlayAudio(StartSound, 0.5f);
    }
}