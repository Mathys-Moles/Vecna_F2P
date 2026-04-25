using Com.IsartDigital.F2P.Network.Data;
using Com.IsartDigital.F2P.Player.PlayerProfiles;
using UnityEngine;
using UnityEngine.UI;

public class LoadoutInit : MonoBehaviour
{
    [SerializeField] private Text _PassiveText;
    [SerializeField] private Image _Icon;
    [SerializeField] private Text _Name;
    [SerializeField] private Image _Background;

    private void Start()
    {
        int lChar = UserDataManager.instance.GetCharacter();
        PlayerArchitecture lArch = ArchetypeHolder.instance.SelectArchetype(lChar);
       
        if(_PassiveText != null)
        {
            _PassiveText.text = lArch.PassiveDesc;
        }
        if(_Icon != null)
        {
            if (lArch.Image != null) _Icon.sprite = lArch.Image;
            else if (lArch.UIColor != null) _Icon.color = lArch.UIColor;
        }
        if(_Background != null)
        {
            _Background.color = lArch.UIColor;
        }
        if(_Name != null)
        {
            _Name.text = lArch.Name;
        }
    }
}
