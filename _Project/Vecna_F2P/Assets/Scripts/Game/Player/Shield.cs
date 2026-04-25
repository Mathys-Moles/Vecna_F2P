using System;
using System.Collections;
using Com.IsartDigital.F2P.Player.PlayerProfiles;
using DG.Tweening;
using PurrNet;
using UnityEngine;

public class Shield : NetworkBehaviour
{
    [Header("References")] [SerializeField]
    private Player _Player;

    [SerializeField] private LayerMask _ShieldLayer;
    [SerializeField] private Transform _BallAnchor;
    public Transform BallAnchor => _BallAnchor;

    private PlayerMovement _PlayerMovement;
    private bool _isCatching;

    //Stacking System
    private bool _IsStackingEnabled;
    private uint _MaxStack; //The amount of bounces to reach before triggering the effect. Only if stacking is enabled.
    private uint _CurrentStack;

    public static event Action<float> OnStackUpdate;
    public static event Action OnStackFull;

    PlayerArchitecture _PlayerProfile;

    private Transform _Fireball;
    [SerializeField] private Transform _FireballPrefab;
    [SerializeField] private Transform _BallPrefab;

    //Visuals & Juiciness
    private void Awake()
    {
        if (_Player != null)
            _PlayerMovement = _Player.GetComponent<PlayerMovement>();

        if (_BallAnchor == null)
            _BallAnchor = transform;

        //Stacking Setup
        _PlayerProfile = _Player.Profile;
        _IsStackingEnabled = _PlayerProfile.IsStackingEnabled;
        _MaxStack = _PlayerProfile.MaxStack;
    }

    private void OnValidate()
    {
        Collider shieldCollider = GetComponent<Collider>();
        if (shieldCollider != null && (_ShieldLayer.value & (1 << shieldCollider.gameObject.layer)) == 0)
        {
            Debug.LogWarning(
                $"Le layer du shield '{LayerMask.LayerToName(shieldCollider.gameObject.layer)}' n'est pas dans _ShieldLayer.");
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        LogicBall lBall;
        int lPlayerId;
        bool lCanApplyPowerSetup = true;

        // Local owner is required for responsive knockback/anchor visuals,
        // server is required for authoritative trajectory updates.

        if (!isServer && !isOwner)
            return;

        if (_isCatching)
            return;
        CallActionServeur( );
        lBall = other.GetComponent<LogicBall>();
        if (lBall == null)
            return;

        //Fire ball on ennemy
        if (!lBall.IsNeutral && lBall.IsOnFire && !lBall.IsOwnedByTeam(_Player.team))
        {
            if (isServer)
            {
                _Player.HitDamage();
                lBall.IsOnFire = false;
            }
            Debug.Log("FIRE BALL PIERCED ENEMY SHIELD AND HIT THE PLAYER.");

            return;
        }

        //Fire ball on ally (with another power)
        else if (!lBall.IsNeutral && lBall.IsOnFire && lBall.IsOwnedByTeam(_Player.team) && _Player.Profile.Power != SpecialFeature.FireBall)
        {
            if (isServer)
                lBall.IsOnFire = false;
            lCanApplyPowerSetup = false;
            Debug.Log("FIRE BALL DISABLED AS IT TOUCHED AN ALLY WITH AN UNMATCHING POWER.");
        }

        if (isServer && lBall.IsNeutral)
            lBall.ClaimBallSide(_Player.TeamColor, _Player.team);

        //Stacking only applies when the shield actually handles the ball.
        if (_IsStackingEnabled)
        {
            if (_CurrentStack < _MaxStack - 1)
            {
                _CurrentStack++;
                OnStackUpdate?.Invoke((float)_CurrentStack/(_MaxStack-1));
            }
            else
            {
                _CurrentStack = 0;
                OnStackFull?.Invoke();
                Debug.Log("FULL SHIELD STACK: Ready to execute.");
            }
        }

        //Fire ball on ennemy
        if (lBall.IsOnFire && lBall._CurrentTeam != _Player.team)
        {
            if (isServer)
                lBall.IsOnFire = false;
            Debug.Log("FIRE BALL TOUCHED ENNEMY SHIELD!");

            return;
        }

        //Fire ball on ally (with another power)
        else if (lBall.IsOnFire && lBall._CurrentTeam == _Player.team && _Player.Profile.Power != SpecialFeature.FireBall)
        {
            if (isServer)
                lBall.IsOnFire = false;

            Destroy(lBall.transform.GetChild(0).gameObject);
            Instantiate(_BallPrefab, lBall.transform);
            _Fireball = null;

            Debug.Log("FIRE BALL DISABLED AS IT TOUCHED AN ALLY WITH AN UNMATCHING POWER.");
        }

        //Power Setup
        else if ((_IsStackingEnabled && _CurrentStack == 0) || !_IsStackingEnabled)
        {
            if (!lBall.IsOnFire && _PlayerProfile.Power == SpecialFeature.FireBall)
            {
                lBall.IsOnFire = true;

                //Visuals & Juiciness
                Destroy(lBall.transform.GetChild(0).gameObject);

                if (_Fireball == null)
                {
                    _Fireball = Instantiate(_FireballPrefab, lBall.transform);

                    //Size
                    float lSize = _Fireball.GetChild(0).GetComponent<ParticleSystem>().main.startSize.constant;
                    _Fireball.GetChild(0).DOScale(lSize + .6f, .3f).SetEase(Ease.OutBack); //Animated Texture
                }
            }

            else if (!lBall.CanStunPlayers && _PlayerProfile.Power == SpecialFeature.StunOnImpact)
                lBall.CanStunPlayers = true;
        }

        if (_PlayerProfile.Power == SpecialFeature.FireBall)
        {
            lBall.CurrentBounceCount = 0;
            Debug.Log("RESET BOUNCE COUNT");
        }

        lPlayerId = _Player != null ? _Player.GetInstanceID() : 0;
        if (!lBall.CanBeAttachedByShield(lPlayerId))
            return;

        StartCoroutine(CatchAndRecoil(lBall));
    }

    [ObserversRpc]
    private void CallActionClient() => Player.DoPushBall?.Invoke();

    [ServerRpc]
    private void CallActionServeur() => CallActionClient();
    private IEnumerator CatchAndRecoil(LogicBall pBall)
    {
        _isCatching = true;

        if (_PlayerMovement != null)
        {
            Vector3 lRecoilDirection = _Player.transform.position - pBall.transform.position;
            lRecoilDirection.y = 0f;
            ApplyCatchRecoilRpc(lRecoilDirection.normalized, _Player.Profile.ShieldCatchKnockbackDistance,
                _Player.Profile.ShieldCatchKnockbackDuration);
        }

        float lAttachDuration = _Player.Profile.ShieldCatchKnockbackDuration;
        float lLockDuration = _Player.Profile.ShieldLockDuration;
        pBall.BeginShieldAttach(_Player.GetInstanceID(), this, pBall.transform.position, lAttachDuration);

        yield return new WaitForSeconds(lLockDuration);

        if (pBall != null)
        {
            Vector3 lReleaseDirection = _Player.transform.forward;
            lReleaseDirection.y = 0f;
            if (lReleaseDirection.sqrMagnitude < 0.0001f) lReleaseDirection = transform.forward;

            float lReleaseSpeedMultiplier = _Player.Profile.ShieldReleaseSpeedMultiplier;
            pBall.ReleaseFromShield(lReleaseDirection.normalized, lReleaseSpeedMultiplier);
            _Player.InvokeShieldReleaseEffect(this, pBall);
        }

        ReleaseCatchLockRpc();

        _isCatching = false;
    }

    [ObserversRpc(runLocally: true)]
    private void ApplyCatchRecoilRpc(Vector3 pDirection, float pDistance, float pDuration)
    {
        if (_PlayerMovement == null)
            return;

        _PlayerMovement.ApplyKnockback(pDirection, pDistance, pDuration);
        _PlayerMovement.SetMovementLockMode(PlayerMovement.MovementLockMode.RotationOnly);
    }

    [ObserversRpc(runLocally: true)]
    private void ReleaseCatchLockRpc()
    {
        if (_PlayerMovement == null)
            return;

        _PlayerMovement.SetMovementLockMode(PlayerMovement.MovementLockMode.Normal);
    }
}