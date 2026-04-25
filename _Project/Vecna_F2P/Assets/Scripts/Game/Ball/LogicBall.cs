using Com.IsartDigital.F2P.Juiciness;
using DG.Tweening;
using PurrNet;
using System;
using System.Collections;
using UnityEngine;

//Author: Mathys MOLES & Clément DUCROQUET

public class LogicBall : NetworkBehaviour
{
    public event Action<Vector3, Vector3> BounceReached;

    [Header("Settings GD")]
    [SerializeField] private float _moveSpeed;
    [SerializeField] private float _maxSpeed;
    [SerializeField] private float _playerStunMaxDistance = 100f;
    [SerializeField] private int _nBounceMax = 3;
    [SerializeField, Tooltip("The maximum number of bounce before the current power is disabled.")] private uint _MaxBounceToKeepEffect = 1;
    [SerializeField] private LayerMask _collisionLayer;
    [SerializeField] private int _nBounceTriggerNewTrajectory = 2;

    [SerializeField]
    private Color _neutralBallColor;

    [SerializeField] private Transform _BallPrefab;
    [SerializeField] private Transform _ShockWavePrefab;
    [SerializeField] public Color _BallColor { get; private set; }

    private SyncVar<Vector3[]> _trajectory = new(null);
    private SyncVar<float> _duration = new(0f);
    public float MoveSpeed
    {
        get { return _moveSpeed; }
        set { 
            _moveSpeed = Mathf.Clamp(value,0f, _maxSpeed);
        }
    }

    [SerializeField] private AudioClip BounceSound, ReleaseSound, ShockwaveSound;

    // Shield lock state
    public bool isAttachedToShield = false;
    private Transform _ShieldAnchor;
    private Vector3 _ShieldAttachStartPosition;
    private double _ShieldAttachStartTime;
    private float _ShieldAttachDuration;
    private int _LastShieldOwnerId;
    private double _ReattachBlockedUntilTime;

    // Trajectory utility
    private double _startTime = 0f;
    private float _totalPathDistance = 0f;
    private int _currentIndex = 0;
    private bool _isRun = false;
    private bool _hasRequestedNextTrajectory = false;

    public bool _CurrentTeam { get; private set; }
    public bool IsNeutral { get; private set; } = true;

    //Ball Properties
    public bool IsOnFire { get; set; }
    public uint CurrentBounceCount;
    public bool CanStunPlayers { get; set; }

    protected override void OnSpawned(bool asServer)
    {
        base.OnSpawned(asServer);
        Subscib(true);
        ApplyBallState(_neutralBallColor, false, true);

        if (isServer) CallTrajectoryAndFire();
        else
        {
            if (_trajectory.value != null && _trajectory.value.Length > 1)
            {
                float dist = CalculateTotalDistance(_trajectory.value);
                SetupLocalMove(_trajectory.value, dist);
            }
        }
    }

    protected override void OnDespawned(bool asServer)
    {
        base.OnDespawned(asServer);
        Subscib(false);
    }

    private void Subscib(bool pState)
    {
        if (pState) _trajectory.onChanged += OnTrajectoryChanged;
        else _trajectory.onChanged -= OnTrajectoryChanged;
    }

    private void Update()
    {
        if (isAttachedToShield)
        {
            FollowShieldAnchor();
            return;
        }

        if (_isRun && _trajectory != null && _trajectory.value.Length > 0)
            FlowTrajectory();
    }

    [ContextMenu("CallTrajectoryAndFire")]
    public void CallTrajectoryAndFire()
    {
        _hasRequestedNextTrajectory = true;
        RequestNewTrajectoryRpc(transform.position, transform.forward);
    }

    public void BeginShieldAttach(int pPlayerId, Shield pShield, Vector3 pStartPosition, float pDuration)
    {
        if (!isServer)
            return;

        ApplyShieldAttachRpc(pPlayerId, pShield, pStartPosition, pDuration);
    }

    public void RedirectBall(Vector3 pDirection, float pSpeedMultiplier)
    {
        ReleaseBall(pDirection, pSpeedMultiplier, true);
    }

    public void ReleaseFromShield(Vector3 pDirection, float pSpeedMultiplier)
    {
        if (!isServer)
            return;

        ClearShieldAttachRpc();
        SetNeutralState();
        ReleaseBall(pDirection, pSpeedMultiplier, ShouldApplyShieldReleaseSpeedMultiplier());
    }

    public bool CanBeAttachedByShield(int pPlayerId)
    {
        if (isAttachedToShield)
            return false;

        if (GetTime() < _ReattachBlockedUntilTime && pPlayerId == _LastShieldOwnerId)
            return false;

        return true;

    }

    public bool IsOwnedByTeam(bool pTeam)
    {
        return !IsNeutral && _CurrentTeam == pTeam;
    }

    public void ClaimBallSide(Color pColor, bool pTeam)
    {
        if (!isServer)
            return;

        ApplyBallSideRpc(pColor, pTeam, false);
    }

    public void SetNeutralState()
    {
        if (!isServer)
            return;

        ApplyBallSideRpc(_neutralBallColor, _CurrentTeam, true);
    }


    private void FollowShieldAnchor()
    {
        if (_ShieldAnchor == null)
            return;

        Vector3 lTargetPos = _ShieldAnchor.position;
        if (_ShieldAttachDuration <= 0f)
        {
            transform.position = lTargetPos;
            return;
        }

        double lElapsed = GetTime() - _ShieldAttachStartTime;
        float lRatio = Mathf.Clamp01((float)lElapsed / _ShieldAttachDuration);
        transform.position = Vector3.Lerp(_ShieldAttachStartPosition, lTargetPos, lRatio);
    }

    private void ReleaseBall(Vector3 pDirection, float pSpeedMultiplier, bool pApplySpeedMultiplier)
    {
        isAttachedToShield = false;
        _ShieldAnchor = null;
        _ReattachBlockedUntilTime = GetTime() + 0.2d;

        Vector3 lReleaseDirection = pDirection.sqrMagnitude < 0.0001f ? transform.forward : pDirection.normalized;
        if (pApplySpeedMultiplier)
            MoveSpeed = Mathf.Max(0.01f, MoveSpeed * Mathf.Max(0.01f, pSpeedMultiplier));

        transform.position += lReleaseDirection * 0.15f;

        _hasRequestedNextTrajectory = true;
        RequestNewTrajectoryRpc(transform.position, lReleaseDirection);

        PlayReleaseSound();
    }

    [ObserversRpc(runLocally : true)]
    private void PlayReleaseSound()
    {
        Manager_Audio.Instance.PlayOneShot(ReleaseSound);
    }

    // crade debug
    private bool ShouldApplyShieldReleaseSpeedMultiplier()
    {
        if (GameManager.Instance != null) return GameManager.Instance.IsSuddenDeathPhase;
        else 
        { 
            GameManager gm = FindFirstObjectByType<GameManager>();
            if (gm != null) return gm.IsSuddenDeathPhase;
            else return false;
        }
    }

    private void FlowTrajectory()
    {
        float lRatio = GetLocalTimeRatio();

        if (lRatio >= 1f)
        {
            _isRun = false;
            return;
        }

        Vector3 newPos = GetPositionOnPathConstantly(_trajectory.value, lRatio);

        transform.position = new Vector3(newPos.x, transform.position.y, newPos.z);
    }

    private Vector3 GetPositionOnPathConstantly(Vector3[] lPath, float ratio)
    {
        if (lPath == null || lPath.Length < 2) return transform.position;

        float lTargetDist = ratio * _totalPathDistance;
        float lCurrentDist = 0f;

        for (int i = 0; i < lPath.Length - 1; i++)
        {
            float lSegmentDist = Vector3.Distance(lPath[i], lPath[i + 1]);

            if (lCurrentDist + lSegmentDist >= lTargetDist)
            {
                if (i > _currentIndex)
                {
                    _currentIndex = i;
                    OnBounceReached();
                }

                float lLocalRatio = (lTargetDist - lCurrentDist) / lSegmentDist;
                return Vector3.Lerp(lPath[i], lPath[i + 1], lLocalRatio);
            }

            lCurrentDist += lSegmentDist;
        }

        return lPath[lPath.Length - 1];
    }

    private void OnBounceReached()
    {
        RaiseBounceReached();
        LookAtNextTrajectoryPoint();
        PlayBounceSound();

        if (!isServer)
            return;

        UpdateFireBounceState();
        
        //Récupérer tous les joueurs > depuis le GameManager ?
        //Évaluer la distance de chaque joueur par rapoort à la position actuelle de la balle
        //Si la distance est inférieure au range max, on applique le stun au player concerné.
        //Pour le stun: on bloque le déplacement du joueur pendant un cours instant.
        //Et on le pousse dans la direction opposée à la balle (paramétrer une certaine force, vitesse, etc. si besoin).
        //Le stun est-il déjà codé ?
        //Attention à la réplication server/client.

        //Player Stun System (Server Sided)
        TryStunPlayersOnBounce();
        TryRequestTrajectoryAfterBounce();
    }

    [ObserversRpc(runLocally: true)]
    private void PlayBounceSound()
    {
        Manager_Audio.Instance.PlayOneShot(BounceSound);
    }

    private void RaiseBounceReached()
    {
        if (_trajectory == null || _trajectory.value == null)
            return;

        if (_currentIndex <= 0 || _currentIndex + 1 >= _trajectory.value.Length)
            return;

        Vector3 lBouncePoint = _trajectory.value[_currentIndex];
        Vector3 lIncomingDirection = lBouncePoint - _trajectory.value[_currentIndex - 1];
        Vector3 lOutgoingDirection = _trajectory.value[_currentIndex + 1] - lBouncePoint;

        if (lIncomingDirection.sqrMagnitude < 0.0001f || lOutgoingDirection.sqrMagnitude < 0.0001f)
            return;

        Vector3 lBounceNormal = (lOutgoingDirection.normalized - lIncomingDirection.normalized).normalized;
        if (lBounceNormal.sqrMagnitude < 0.0001f)
            return;

        BounceReached?.Invoke(lBouncePoint, lBounceNormal);
    }

    private void LookAtNextTrajectoryPoint()
    {
        if (_currentIndex + 1 >= _trajectory.value.Length)
            return;

        Vector3 lNextPoint = _trajectory.value[_currentIndex + 1];
        lNextPoint.y = transform.position.y;
        transform.LookAt(lNextPoint);
    }

    [ObserversRpc]
    private void UpdateFireBounceState()
    {
        if (!IsOnFire)
            return;

        if (CurrentBounceCount < _MaxBounceToKeepEffect)
            CurrentBounceCount++;
        else
        {
            CurrentBounceCount = 0;
            IsOnFire = false;

            Destroy(transform.GetChild(0).gameObject);
            Instantiate(_BallPrefab, transform);
        }

        Screenshake.Instance.StartCameraShake(1.5f, 2f);
    }

    private void TryStunPlayersOnBounce()
    {
        if (!CanStunPlayers)
            return;

        Vector2 lBallPosition = transform.position;

        foreach (Player lPlayer in GameManager.Instance.PlayersInRound)
        {
            Transform lPlayerTransform = lPlayer.transform;
            Vector2 lPlayerPosition = new Vector2(lPlayerTransform.position.x, lPlayerTransform.position.z);
            float lDistance = Vector2.Distance(lBallPosition, lPlayerPosition);

            if (lDistance > _playerStunMaxDistance)
                continue;

            Debug.Log("Stun Current Player");

            PlayerMovement lPlayerMovement = lPlayer.GetComponent<PlayerMovement>();
            Vector2 lKnockbackDirection = lPlayerPosition - lBallPosition;
            lKnockbackDirection.Normalize();

            //Movement Lock
            lPlayer.GetComponent<PlayerMovement>().SetMovementLockMode(PlayerMovement.MovementLockMode.Locked);

            /*lPlayerMovement.ApplyKnockback(
                lKnockbackDirection,
                lPlayer.Profile.BallCollisionKnockbackDistance,
                lPlayer.Profile.BallCollisionKnockbackDuration
            );*/

            ApplyShockwaveStunRpc(lPlayerMovement, lKnockbackDirection, lPlayer.Profile.BallCollisionKnockbackDistance, lPlayer.Profile.BallCollisionKnockbackDuration);
        }

        Debug.Log("RETIRER LES COMMENTAIRES CI-DESSUS");

        CanStunPlayers = false;

        Manager_Audio.Instance.PlayOneShot(ShockwaveSound);

        ShockWaveEffect();
    }

    [ObserversRpc(runLocally: true)]
    private void ShockWaveEffect()
    {
        //Animation & Juiciness
        Screenshake.Instance.StartCameraShake(1f, 1f);

        Transform _ShockWave = Instantiate(_ShockWavePrefab, transform.position, Quaternion.identity, transform.parent);
        _ShockWave.GetChild(0).localScale = Vector3.zero;

        _ShockWave.GetChild(0).DOScale(10f, 1f).SetEase(Ease.OutBack);

        StartCoroutine(ShockWaveFade(_ShockWave, 1.5f)); 
    }

    private IEnumerator ShockWaveFade(Transform pTransform, float pDuration)
    {
        float lElapsedTime = 0;
        Transform lTransform = pTransform.GetChild(0);
        ParticleSystem.MainModule lMain = lTransform.GetComponent<ParticleSystem>().main;
        Color lColor = lMain.startColor.color;

        while (lElapsedTime < pDuration)
        {
            lElapsedTime += Time.deltaTime;
            lMain.startColor = new Color(lColor.r, lColor.g, lColor.b, Mathf.Lerp(1, 0, lElapsedTime / pDuration));

            yield return null;
        }

        Destroy(pTransform.gameObject);
    }

    [ObserversRpc(runLocally: true)]
    private void ApplyShockwaveStunRpc(PlayerMovement pPlayerMovement, Vector3 pDirection, float pDistance, float pDuration)
    {
        if (pPlayerMovement == null)
            return;

        pPlayerMovement.SetTemporaryMovementLockMode(PlayerMovement.MovementLockMode.Locked, pDuration);
        pPlayerMovement.ApplyKnockback(pDirection, pDistance, pDuration);


    }

    private void TryRequestTrajectoryAfterBounce()
    {
        if (_currentIndex < _nBounceTriggerNewTrajectory || _hasRequestedNextTrajectory)
            return;

        _hasRequestedNextTrajectory = true;
        RequestNewTrajectoryRpc(transform.position, transform.forward);
    }

    [ServerRpc]
    public void RequestNewTrajectoryRpc(Vector3 pCurrentPos, Vector3 pCurrentDir)
    {
        Vector3[] lNewPath = TrajectoryRay.GetTrajectoryRay(pCurrentPos, pCurrentDir, _nBounceMax, _collisionLayer);

        if (lNewPath != null && lNewPath.Length > 1)
        {
            float lDist = CalculateTotalDistance(lNewPath);

            _duration.value = lDist / MoveSpeed;
            _trajectory.value = lNewPath;

            SetupLocalMove(lNewPath, lDist);
        }
    }

    [ObserversRpc(runLocally: true)]
    private void ApplyShieldAttachRpc(int pPlayerId, Shield pShield, Vector3 pStartPosition, float pDuration)
    {
        isAttachedToShield = true;
        _isRun = false;
        _hasRequestedNextTrajectory = false;
        _LastShieldOwnerId = pPlayerId;
        _ShieldAnchor = pShield != null ? pShield.BallAnchor : null;
        _ShieldAttachStartPosition = pStartPosition;
        _ShieldAttachStartTime = GetTime();
        _ShieldAttachDuration = Mathf.Max(0f, pDuration);

        if (_ShieldAnchor != null)
            FollowShieldAnchor();
    }

    [ObserversRpc(runLocally: true)]
    private void ClearShieldAttachRpc()
    {
        isAttachedToShield = false;
        _ShieldAnchor = null;
    }


    private void OnTrajectoryChanged(Vector3[] lNewPath)
    {
        if (isServer) return;

        if (lNewPath != null && lNewPath.Length > 1)
        {
            float dist = CalculateTotalDistance(lNewPath);
            SetupLocalMove(lNewPath, dist);
        }
    }

    //

    public void ChangeBallSide(Color pColor, float pDuration, bool pTeam)
    {
        if (!isServer)
            return;

        ApplyBallSideRpc(pColor, pTeam, false);
    }

    [ObserversRpc(runLocally: true)]
    private void ApplyBallSideRpc(Color pColor, bool pTeam, bool pIsNeutral)
    {
        Renderer lRenderer = GetComponent<Renderer>();
        if (lRenderer != null)
            lRenderer.material.color = pColor;

        _BallColor = pColor;
        _CurrentTeam = pTeam;
        IsNeutral = pIsNeutral;
    }

    private void ApplyBallState(Color pColor, bool pTeam, bool pIsNeutral)
    {
        Renderer lRenderer = GetComponent<Renderer>();
        if (lRenderer != null)
            lRenderer.material.color = pColor;

        _BallColor = pColor;
        _CurrentTeam = pTeam;
        IsNeutral = pIsNeutral;
    }

    private void SetupLocalMove(Vector3[] lPath, float lTotalDist)
    {
        _totalPathDistance = lTotalDist;
        _startTime = GetTime();
        _currentIndex = 0;
        _isRun = true;
        _hasRequestedNextTrajectory = false;
    }

    private float GetLocalTimeRatio()
    {
        float lDuration = _duration.value;
        if (lDuration <= 0f) return 1f;

        double lElapsed = GetTime() - _startTime;
        return Mathf.Clamp01((float)lElapsed / lDuration);
    }

    private float CalculateTotalDistance(Vector3[] pPath)
    {
        float lDist = 0f;
        for (int i = 0; i < pPath.Length - 1; i++)
            lDist += Vector3.Distance(pPath[i], pPath[i + 1]);
        return lDist;
    }

    private double GetTime() => DateTimeOffset.UtcNow.ToUnixTimeMilliseconds() / 1000.0d;
}
