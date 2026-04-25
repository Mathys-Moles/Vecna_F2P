using PurrNet;
using Unity.VisualScripting;
using UnityEngine;

[RequireComponent(typeof(Player))]
public class PlayerCloseCollider : NetworkBehaviour
{
    private const string PLAYER_BOUNDS_LAYER_NAME = "Wall";
    private const float WALL_KNOCKBACK_DISTANCE_MULTIPLIER = 5f;

    private Player _player;
    private PlayerMovement playerMovement;
    private Collider _triggerCollider;

    private void Awake()
    {
        _player = GetComponent<Player>();
        playerMovement = _player.GetComponent<PlayerMovement>();
        _triggerCollider = GetComponent<Collider>();
    }

    private void OnTriggerEnter(Collider other)
    {
        Debug.Log("T'es stupide");
        if (other.gameObject.CompareTag(PLAYER_BOUNDS_LAYER_NAME))
        {
            Debug.Log("Bing");
            Vector3 lWallImpactNormal = -GetImpactNormal(other, transform.position - other.transform.position);
            playerMovement.ApplyKnockback(
                lWallImpactNormal,
                _player.Profile.PlayerCollisionKnockbackDistance * WALL_KNOCKBACK_DISTANCE_MULTIPLIER,
                _player.Profile.PlayerCollisionKnockbackDuration);
            playerMovement.SetTemporaryMovementLockMode(
                PlayerMovement.MovementLockMode.Locked,
                _player.Profile.PlayerCollisionKnockbackDuration);
            return;
        }

        if (other.gameObject.TryGetComponent(out LogicBall lBall))
        {
            if (lBall.isAttachedToShield) return;

            bool lShouldHandleAsFriendlyHit = lBall.IsNeutral || lBall.IsOwnedByTeam(_player.team);

            if (isServer && lBall.IsNeutral)
                lBall.ClaimBallSide(_player.TeamColor, _player.team);

            if (lShouldHandleAsFriendlyHit)
            {
                playerMovement.ApplyKnockback(lBall.transform.forward, _player.Profile.BallCollisionKnockbackDistance, _player.Profile.BallCollisionKnockbackDuration);
                playerMovement.SetTemporaryMovementLockMode(PlayerMovement.MovementLockMode.Locked, _player.Profile.BallCollisionKnockbackDuration);
                Vector3 lImpactNormal = GetImpactNormal(other, lBall.transform.forward);
                lBall.RedirectBall(lImpactNormal, _player.Profile.BallRedirectSpeedMultiplier);
                return;
            }

            _player.HitDamage();
            return;
        }

        Player lOtherPlayer = other.GetComponent<Player>();
        if (lOtherPlayer == null)
            lOtherPlayer = other.GetComponentInParent<Player>();

        if (lOtherPlayer == null || lOtherPlayer == _player)
            return;

        if (!isOwner)
            return;

        Vector3 lKnockbackDirection = transform.position - lOtherPlayer.transform.position;
        lKnockbackDirection.y = 0f;

        if (lKnockbackDirection.sqrMagnitude < 0.0001f)
            lKnockbackDirection = transform.forward;

        if(playerMovement != null)      playerMovement.ApplyKnockback(
            lKnockbackDirection.normalized,
            _player.Profile.PlayerCollisionKnockbackDistance,
            _player.Profile.PlayerCollisionKnockbackDuration);
    }

    private Vector3 GetImpactNormal(Collider pOtherCollider, Vector3 pFallbackDirection)
    {
        if (_triggerCollider != null &&
            Physics.ComputePenetration(
                pOtherCollider,
                pOtherCollider.transform.position,
                pOtherCollider.transform.rotation,
                _triggerCollider,
                _triggerCollider.transform.position,
                _triggerCollider.transform.rotation,
                out Vector3 lSeparationDirection,
                out _))
        {
            lSeparationDirection.y = 0f;
            if (lSeparationDirection.sqrMagnitude > 0.0001f)
                return lSeparationDirection.normalized;
        }

        if (_triggerCollider != null)
        {
            Vector3 lClosestPoint = _triggerCollider.ClosestPoint(pOtherCollider.transform.position);
            Vector3 lSurfaceNormal = pOtherCollider.transform.position - lClosestPoint;
            lSurfaceNormal.y = 0f;
            if (lSurfaceNormal.sqrMagnitude > 0.0001f)
                return lSurfaceNormal.normalized;
        }

        pFallbackDirection.y = 0f;
        if (pFallbackDirection.sqrMagnitude > 0.0001f)
            return pFallbackDirection.normalized;

        return transform.forward;
    }
}
