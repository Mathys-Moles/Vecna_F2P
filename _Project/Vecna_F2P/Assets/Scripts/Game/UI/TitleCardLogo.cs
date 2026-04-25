using DG.Tweening;
using UnityEngine;
using UnityEngine.SceneManagement;

public class TitleCardLogo : MonoBehaviour
{
    [SerializeField] private string _MainMenu;
    [SerializeField] private string _FTUE;
    //[SerializeField] private Vector3[] _Position; temp
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        transform.localScale = Vector3.zero;
        DOTween.Init();
        transform.DOScale(Vector3.one * 1.5f, 1f);
        transform.DOScale(Vector3.one, 1f).SetEase(Ease.OutBounce).SetDelay(1).OnComplete(SwitchToMain);
    }

    private void SwitchToMain()
    {
        /*if(UserDataManager.instance.HasPlayedBefore == false && _FTUE!=null)
        {
            
            SceneManager.LoadScene(_FTUE, LoadSceneMode.Single); //Change to FTUE scene
        }
        else*/ SceneManager.LoadScene(_MainMenu, LoadSceneMode.Single); //Change to main menu
    }
}
