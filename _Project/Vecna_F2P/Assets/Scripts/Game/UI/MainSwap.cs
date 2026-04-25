using UnityEngine;

public class MainSwap : BaseButton
{
    [SerializeField] private GameObject _Replacement = null;
    //[SerializeField] private int _ParentDistance = 0;
    public const string TAG = "CenterScreenPart";
    protected override void OnClick()
    {
        GameObject lOld = GameObject.FindWithTag(TAG);
        if (_Replacement != null && lOld != null)
        {
            Instantiate(_Replacement, lOld.transform.parent);
            Destroy(lOld);
        }
        else Debug.Log("Not defined.");
    }

    /*private Transform ParentSet() // I CAN JUST TAKE THE PARENT OF THE OLD ONE!!! >:(
    {
        Transform lTrans = transform;
        for(int i  = 0; i < _ParentDistance; i++)
        {
            lTrans = lTrans.parent;
        }
        return lTrans;
    }*/
}
