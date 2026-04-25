using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

public class SuddenDeath : MonoBehaviour
{

    private Text _Text;
    void Start()
    {
        GameManager.onSuddenDeath += SDActivate;
        _Text = gameObject.GetComponent<Text>();
        _Text.color = Color.clear;
    }

    private void SDActivate()
    {
        transform.localScale = Vector3.one;
        _Text.color = Color.black;
        DOTween.Init();
        transform.DOScale(Vector3.one * 3, 2f);
        _Text.DOColor(Color.clear,2f).SetEase(Ease.InOutSine);
    }

    private void OnDestroy()
    {
        GameManager.onSuddenDeath -= SDActivate;

    }
}
