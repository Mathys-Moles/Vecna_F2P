using UnityEngine;
using UnityEngine.UI;

public class ConfirmationInit : MonoBehaviour
{
    [SerializeField] private Text _ConfirmationBox;
    [SerializeField] private Text _AreYouSure;
    [SerializeField] private GameObject _ConfirmButton;

    private const string CONFIRM_TEXT = "Are you sure you want to buy: ";
    private const string QUESTION = "?";

    public void Init(string pBoughtItem, string pPriceString, int pPrice, int[] pCategory, int[] pUnlock)
    {
        _AreYouSure.text = CONFIRM_TEXT + pBoughtItem + QUESTION;
        _ConfirmationBox.text = pPriceString;
        _ConfirmButton.GetComponent<MoneyChange>().ChangePrice(pPrice);
        if (pCategory != null && pUnlock != null && pCategory.Length == pUnlock.Length) _ConfirmButton.GetComponent<UnlockItems>().Init(pCategory, pUnlock);
    }
}
