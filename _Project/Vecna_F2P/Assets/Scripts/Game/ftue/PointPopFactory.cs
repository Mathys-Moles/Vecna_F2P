using UnityEngine;
using UnityEngine.UI;

public class PointPopFactory : MonoBehaviour
{
    [SerializeField] private Transform[] PathOne;
    [SerializeField] private Transform[] PathTwo;
    [SerializeField] private GameObject _pointPopPrefab;
    [SerializeField] private Slider _slider;
    [SerializeField] private float _point;
    [SerializeField] private FTUEManager _ftueManager;
    private bool _alt;
    private bool _Alt => _alt = !_alt;
[ContextMenu("in")]
    public void CreatPop()
    {
        GameObject lObj = Instantiate(_pointPopPrefab, _ftueManager.player.transform.position, transform.rotation, transform);
        PointPop lPop = lObj.GetComponent<PointPop>();
        lPop.Pop(_Alt ? PathOne : PathTwo, _slider, _point);
    }
}