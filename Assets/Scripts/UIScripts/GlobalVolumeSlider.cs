using System;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.UI;

public class GlobalVolumeSlider : MonoBehaviour
{
    [SerializeField] private Volume globalVolume;
    [SerializeField] private Slider slider;
    [SerializeField] private TextMeshProUGUI sliderValueText;
    [SerializeField] private ScaleType valueType = ScaleType.Percentage;
    private ClampedFloatParameter grainIntensity;
    

    private void Start()
    {
        globalVolume.profile.TryGet(out FilmGrain grain);
        grainIntensity = grain.intensity;
        slider.value = grainIntensity.value;
        SetLevel(grainIntensity.value);
        SetText(grainIntensity.value);
    }

    public void SetLevel(float sliderValue)
    {
        SetText(sliderValue);
        grainIntensity.value = sliderValue;
    }
    private void SetText(float value)
    {
        switch (valueType)
        {
            case ScaleType.Percentage:
                float valuePercent = value * 100;
                sliderValueText.SetText($"{(int)valuePercent}");
                break;
            case ScaleType.Decimals:
                sliderValueText.SetText($"{value:N2}");
                break;
        }
    }
}
