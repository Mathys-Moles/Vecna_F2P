using UnityEngine;
using UnityEngine.UI;

public class SpawnConfirmation : BaseButton
{
    [SerializeField] private Transform _ToBeParent;
    [SerializeField] private ConfirmationInit _ConfirmBox;
    [SerializeField] private int[] _Category;
    [SerializeField] private int[] _Index;
    [SerializeField] private int _Credits;
    [SerializeField] private string _Price=null;
    [SerializeField] private string _Name=null;

    private void Start()
    {
        if (_Name != "" && _Price != "")
        {
            GetComponentInChildren<Text>().text = _Name + "\n\n" + _Price;
            UserDataManager.OnCreditChange += CheckCredits;
            if (!UserDataManager.instance.CreditCheck(_Credits) || _Price == null) m_button.interactable = false;
            else m_button.interactable = true;
        }
        else
        {
            m_button.interactable = false;
        }
        
    }
    protected override void OnClick()
    {
        ConfirmationInit lConfirm = Instantiate(_ConfirmBox, _ToBeParent);
        lConfirm.Init(_Name, _Price,_Credits,_Category,_Index);
    }

    private void CheckCredits()
    {
        if (!UserDataManager.instance.CreditCheck(_Credits) || _Price == null) m_button.interactable = false;
        else m_button.interactable = true;
    }

    private void OnDestroy()
    {
        UserDataManager.OnCreditChange -= CheckCredits;
    }
}
