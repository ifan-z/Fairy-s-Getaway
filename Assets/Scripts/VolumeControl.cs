using UnityEngine;
using UnityEngine.Audio;

public class VolumeControl : MonoBehaviour
{
    [SerializeField] private AudioMixer audioMixer;

    public void SetVolume(float sliderValue)
    {
        audioMixer.SetFloat("Master Volume", Mathf.Log10(sliderValue) * 20);
    }

    void Awake()
    {
        // if (backgroundMusic == null)
        // {
        //     backgroundMusic = this;
        //     DontDestroyOnLoad(backgroundMusic);
        // } else
        // {
        //     Destroy(gameObject);
        // }
    }
}
