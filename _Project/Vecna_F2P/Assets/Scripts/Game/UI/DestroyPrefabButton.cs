using UnityEngine;

public class DestroyPrefabButton : BaseButton
{
    [SerializeField] private GameObject _ToDelete = null;
    [SerializeField] private string _Tag = null;

    protected override void OnClick()
    {
        if (_ToDelete != null)
        {
            Destroy(_ToDelete);
        }
        else if (_Tag != null)
        {
            Destroy(GameObject.FindWithTag(_Tag));
        }
        else Debug.Log("Nothing to delete");
    }
}
