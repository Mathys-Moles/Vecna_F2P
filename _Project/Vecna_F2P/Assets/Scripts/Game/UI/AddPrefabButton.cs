using UnityEngine;

public class AddPrefabButton : BaseButton
{
    [SerializeField] private GameObject _Prefab;
    [SerializeField] private int _Parent;
    protected override void OnClick()
    {
        Instantiate(_Prefab,ParentSet());
    }

    private Transform ParentSet() 
    {
        Transform lTrans = transform;
        for(int i  = 0; i < _Parent; i++)
        {
            lTrans = lTrans.parent;
        }
        return lTrans;
    }
}
