using Com.IsartDigital.F2P.Player.PlayerProfiles;
using UnityEngine;
using UnityEngine.UI;

public class CharacterChange : BaseButton
{
    [SerializeField] private int _CharNum = 0;
    [SerializeField] private Image _Background;
    [SerializeField] private Image _Visual;
    
    private void Start()
    {
        PlayerArchitecture lHold = ArchetypeHolder.instance.SelectArchetype(_CharNum);
        if (lHold != null)
        {
            if (lHold.Image != null) _Visual.sprite = lHold.Image;
            else _Visual.color = lHold.UIColor;
            m_button.GetComponentInChildren<Text>().text = lHold.Name;
            _Background.color = lHold.UIColor;
        }
        else Debug.Log("Failed to initialize, make sure you have ArchetypeHolder in your scene.");
    }
    protected override void OnClick()
    {
        UserDataManager.instance.CharacterChange(_CharNum);
    }
}
