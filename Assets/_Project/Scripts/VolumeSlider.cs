using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

[RequireComponent(typeof(Slider))]
public class VolumeSlider : MonoBehaviour
{
    [SerializeField] private AudioMixerGroup _audioMixerGroup;

    protected Slider _slider;

    private void Awake()
    {
        _slider = GetComponent<Slider>();
        _slider.value = _slider.maxValue;
    }

    private void OnEnable()
    {
        _slider.onValueChanged.AddListener(ChangeVolume);
    }

    private void OnDisable()
    {
        _slider.onValueChanged.RemoveListener(ChangeVolume);
    }

    public void ChangeVolume(float volume)
    {
        float maxDbOfVolume = 0f;
        float minDbOfVolume = -80f;

        _audioMixerGroup.audioMixer.SetFloat(_audioMixerGroup.name, Mathf.Lerp(minDbOfVolume, maxDbOfVolume, volume));
    }

    public void EnableInteraction()
    {
        _slider.interactable = true;
    }

    public void DisableInteraction()
    {
        _slider.interactable = false;
    }
}
