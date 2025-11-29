using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

[RequireComponent(typeof(Button))]
public class MuteButton : MonoBehaviour
{
    [SerializeField] private AudioMixerGroup _mixerGroup;
    [SerializeField] private VolumeSlider _masterVolumeSlider;

    private Button _muteButton;
    private float _lastDbValue;

    private void Awake()
    {
        _muteButton = GetComponent<Button>();
    }

    private void OnEnable()
    {
        _muteButton.onClick.AddListener(ToggleVolume);
    }

    private void OnDisable()
    {
        _muteButton.onClick.RemoveListener(ToggleVolume);
    }

    private void ToggleVolume()
    {
        float minDbOfVolume = -80f;

        bool result = _mixerGroup.audioMixer.GetFloat(_mixerGroup.name, out float value);

        if (result)
        {
            if (value > minDbOfVolume)
            {
                _mixerGroup.audioMixer.SetFloat(_mixerGroup.name, minDbOfVolume);

                _lastDbValue = value;

                _masterVolumeSlider.DisableInteraction();
            }
            else
            {
                _mixerGroup.audioMixer.SetFloat(_mixerGroup.name, _lastDbValue);

                _masterVolumeSlider.EnableInteraction();
            }
        }
    }
}
