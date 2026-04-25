using System;
using System.Collections;
using System.Threading.Tasks;
using PurrNet.Modules;
using UnityEngine;

public class ProgressionData : DataBase
{
    public bool FTUEisFinished = false;
    public double finisStamp;
}

public class FTUEManager : MonoBehaviour
{
    private ProgressionData _pd = new();
    private Action DoStep;
    public Player player;
    [SerializeField] private PointPopFactory _point;
[SerializeField] private GameObject _hitTutoText;
[SerializeField] private GameObject _backTutoText;
[SerializeField] private GameObject _enemyBody;

[SerializeField] private Transform _enemyTargetPos;

    private void Update()
    {
        DoStep?.Invoke();
    }

    public void SetPlayer(Player p)
    {
        player = p;
        _pd = new ProgressionData()
        {
            FTUEisFinished = true
        };
        InitMovementStepFirst();
    }

    //Step 01 Movement
    [Header("Step 01 Movement")] [SerializeField]
    private FTUETarget[] _playerTarget;

    [SerializeField] private FTUETarget _playerTargetFirst;
    [SerializeField] private float _targetMarginDistance = 0.5f;

    private void InitMovementStepFirst()
    {
        _playerTargetFirst.Spawn();
        DoStep = OnMovementStepFirst;
    }

    private void OnMovementStepFirst()
    {
        bool lIsAnyFals = true;

        if (!_playerTargetFirst.isCollect &&
            Vector3.Distance(player.transform.position, _playerTargetFirst.transform.position) < _targetMarginDistance)
        {
            _point.CreatPop();
            _playerTargetFirst.Collect();
        }

        if (!_playerTargetFirst.isCollect) lIsAnyFals = false;

        if (!lIsAnyFals) return;
        Debug.Log("finish spep01");
        InitMovementStepAll();
    }

    private void InitMovementStepAll()
    {
        foreach (FTUETarget lTarget in _playerTarget)
            lTarget.Spawn();
        DoStep = OnMovementStepAll;
    }

    private void OnMovementStepAll()
    {
        bool lIsAnyFals = true;
        foreach (FTUETarget lTarget in _playerTarget)
        {
            if (!lTarget.isCollect && Vector3.Distance(player.transform.position, lTarget.transform.position) <
                _targetMarginDistance)
            {
                _point.CreatPop();
                lTarget.Collect();
            }

            if (!lTarget.isCollect) lIsAnyFals = false;
        }

        if (!lIsAnyFals) return;
        Debug.Log("finish spep01");
        InitBallStep();
    }

    //Step 02 Ball
    [Header("Step 02 Ball")] [SerializeField]
    private int _nBallPushToValide = 3;

    private int _pushCount = 0;

    private void InitBallStep()
    {
        GameManager.Instance.StartTimer();
        Player.DoPushBall += UpdatePushCount;
        _hitTutoText.gameObject.SetActive(true);
            StartCoroutine(Blink( FindAnyObjectByType<Shield>().gameObject,10f,Color.green));
        DoStep = OnBallStep;
    }
    private IEnumerator Blink(GameObject pObject, float pDuration, Color pColor, int pBlinkCount = 10)
    {
        Renderer renderer = pObject.GetComponent<Renderer>();
        if (renderer == null) yield break;

        Color originalColor = renderer.material.color;
        float blinkRate = pDuration / (pBlinkCount * 2f);

        for (int i = 0; i < pBlinkCount; i++)
        {
            renderer.material.color = pColor;
            yield return new WaitForSeconds(blinkRate);
            renderer.material.color = originalColor;
            yield return new WaitForSeconds(blinkRate);
        }

        renderer.material.color = originalColor;
    }
  
    private void OnBallStep()
    {
        if (_pushCount < _nBallPushToValide) return;
        Debug.Log("finish step02");
        _hitTutoText.gameObject.SetActive(false);
        Player.DoPushBall -= UpdatePushCount;
        InitFightStep();
    }

    private void UpdatePushCount()
    {
        _pushCount++;
        _point.CreatPop();
    }

    //Step 03 Fight
    [Header("Step 03 Fight")] [SerializeField]
    private Player _enemy;

    private bool _enemyIsDead = false;

    private void InitFightStep()
    {
        _enemy.gameObject.SetActive(true);
        Player.DoDie += GetEnemyDie;
        DoStep = OnFightStep;
        _backTutoText.gameObject.SetActive(true);
        StartCoroutine(Blink(_enemyBody,40f,Color.green,25));
        StartCoroutine(Move(_enemy.gameObject, _enemyTargetPos.position, 5f));
    }
    private IEnumerator Move(GameObject pObject, Vector3 pTarget, float pDuration)
    {
        Vector3 startPosition = pObject.transform.position;
        float elapsed = 0f;

        while (elapsed < pDuration)
        {
            elapsed += Time.deltaTime;
            pObject.transform.position = Vector3.Lerp(startPosition, pTarget, elapsed / pDuration);
            yield return null;
        }

        pObject.transform.position = pTarget;
    }
    private void GetEnemyDie(Player obj)
    {
        if (obj == _enemy) _enemyIsDead = true;
    }

    private void OnFightStep()
    {
        if (!_enemyIsDead) return;
        _enemy.gameObject.SetActive(false);
        _backTutoText.gameObject.SetActive(false);
        for(int i = 0; i < 3; i++) _point.CreatPop();
        Debug.Log("finish step03");
        EndFTUE();
    }

    private void EndFTUE()
    {
        DoStep = null;
        _ =  DataManager.Save(_pd);
       
    }
}