using UnityEngine;

public class UnlockItems : MonoBehaviour
{
    private int[] _Category, _Index;

    public void Unlock()
    {
        //if(_Category!=null && _Index!=null)for (int i = 0; i < _Category.Length; i++)
            //UserDataManager.instance.Unlock(true, _Category[i], _Index[i]);
    }

    public void Init(int[] pCategory, int[] pIndex)
    {
        _Category = pCategory;
        _Index = pIndex;
    }
}
