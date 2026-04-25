using UnityEngine;

public class MoneyChange : MonoBehaviour
{
    [SerializeField] private int _Credit;

    public void CreditChange()
    {
        UserDataManager.instance.CreditChange(_Credit);
    }

    public void ChangePrice(int pCredit)
    {
        _Credit = pCredit;
    }
}
