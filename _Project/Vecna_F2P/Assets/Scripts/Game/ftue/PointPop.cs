using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class PointPop : MonoBehaviour
{
    private Transform[] _path;
    private int _index;
    [SerializeField] private float _minStartSpeed = 0.3f;
    [SerializeField] private float _maxStartSpeed = 1.0f;
    [SerializeField] private float _maxSpeed = 1.0f;
    private float _speed;
    [SerializeField] private float _minScale = 0.3f;
    [SerializeField] private float _maxScale = 1.0f;
    [SerializeField] private AnimationCurve _scaleCurve;
    
    private Vector3 _scale;
    private Vector3 _velocity;
    [SerializeField] private float _timeToSpawn = 0.8f;
    [SerializeField] private float _distanceToSwitch = 2f;
    [SerializeField] private float _distanceToSwitchEnd = 0.3f;
    [SerializeField] private float friction = 0.3f;
    [SerializeField] private float _startMove = 0.2f;
    private bool _move = false;

    private float _point;
    private Slider _slider;

    public void Pop(Transform[] pPath, Slider pSilder, float pPoint)
    {
        _path = pPath;
        _scale = Vector3.one * Random.Range(_minScale, _maxScale);
        _speed = Random.Range(_minStartSpeed, _maxStartSpeed);
        _point = pPoint;
        _slider = pSilder;
        transform.localScale = Vector3.one * 0.4f;
        Spawn();
       
    }

    private void Update() => Move();

    private void Move()
    {
        if (!_move) return;
        _velocity += (_path[_index].position - transform.position).normalized * _speed * Time.deltaTime;
        _velocity = Vector3.ClampMagnitude(_velocity, _maxSpeed);
        transform.position += _velocity * Time.deltaTime;
        _velocity *= friction;

        if ((_path[_index].position - transform.position).magnitude < _distanceToSwitch) UpdateIndex();
    }

    private void UpdateIndex()
    {
        _index++;
        if (_index == _path.Length - 1) _distanceToSwitch = _distanceToSwitchEnd;
        else if (_index == _path.Length) Collect();
    }

    private void Collect()
    {
        _slider.value += _point;
        Destroy(gameObject);
    }

    private void Spawn()
    {
        StartCoroutine(ScaleIt(_scale, _timeToSpawn, true))
            ;
    }

    private IEnumerator ScaleIt(Vector3 pNewScale, float time, bool pMove = true)
    {
        float lElapsedTime = 0f;
        float lRatio = 0f;
        Vector3 lInitScale = transform.localScale;
        while (true)
        {
            lElapsedTime += Time.deltaTime;
            lRatio = lElapsedTime / time;
            transform.localScale = Vector3.Lerp(lInitScale, pNewScale, _scaleCurve.Evaluate(lRatio));
            if(lRatio >= _startMove && pMove == true) _move = true;
            if (lRatio >= 1f) break;
            yield return null;
        }

        _move = pMove;
    }
}