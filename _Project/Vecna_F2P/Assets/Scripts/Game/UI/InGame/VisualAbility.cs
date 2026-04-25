using Com.IsartDigital.F2P.Player.PlayerProfiles;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

public class VisualAbility : MonoBehaviour
{
    [SerializeField] private Slider _Slider;
    [SerializeField] private Image _Visual;
    [SerializeField] private Image _Fill;
    [SerializeField] private ParticleSystem _Particle;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        PlayerArchitecture lArch = ArchetypeHolder.instance.SelectArchetype(UserDataManager.instance.GetCharacter());
        _Fill.color = lArch.UIColor;
        if(lArch.Image != null) _Visual.sprite = lArch.Image;
    }

    private void OnEnable()
    {
        Shield.OnStackUpdate += UpdateValue;
        Shield.OnStackFull += EmptyValue;
    }

    private void UpdateValue(float lValue)
    {
        _Slider.value = lValue;
        if (lValue == 1)//Add VFX
        {
            _Particle.Play();
        }
    }

    private void EmptyValue()
    {
        _Slider.value = 0;
        _Particle.Stop();
    }

    private void OnDestroy()
    {
        Shield.OnStackUpdate -= UpdateValue;
        Shield.OnStackFull -= EmptyValue;
    }


}
