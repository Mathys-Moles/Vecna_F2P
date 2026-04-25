using UnityEngine;
using UnityEngine.UI;

public class CreditUpdate : MonoBehaviour
{
    private Text _Text;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _Text = GetComponent<Text>();
        CreditsUpdate();
        UserDataManager.OnCreditChange += CreditsUpdate;
    }

    private void CreditsUpdate()
    {
        _Text.text = UserDataManager.instance.Credits.ToString() + " C";
    }

    private void OnDestroy()
    {
        UserDataManager.OnCreditChange -= CreditsUpdate;

    }
}
