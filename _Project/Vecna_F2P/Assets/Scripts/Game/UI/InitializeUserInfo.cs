using Com.IsartDigital.F2P.Network.Data;
using UnityEngine;
using UnityEngine.UI;

public class InitializeUserInfo : MonoBehaviour
{
    [SerializeField] private Text _Username;
    [SerializeField] private Text _Credit;
    [SerializeField] private Text _XPNum;
    [SerializeField] private Slider _XPBar;

    private UserData _Data;
    private string _BaseText = " C";


    private async void Start()
    {
        _Data = await DataManager.Get<UserData>();
        _XPNum.text = _Data.xp.ToString();
        int lCurXP = _Data.xp;
        int lGoalXP = 10 * (1 + _Data.level / 10);
        _Credit.text =_Data.credits.ToString() + _BaseText;
        _Username.text = _Data.name;
        _XPBar.value = lCurXP / lGoalXP;
        _Data.name = "Julie";
        _ = DataManager.Save(_Data);
    }
}
