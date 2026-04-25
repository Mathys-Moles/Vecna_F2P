using UnityEngine;
using UnityEngine.UI;

namespace Com.IsartDigital.F2P.Player.PlayerProfiles
{
    [CreateAssetMenu(fileName = "PlayerArchitecture", menuName = "Scriptable Objects/PlayerArchitecture")]
    public class PlayerArchitecture : ScriptableObject
    {
        // Character Properties
        [SerializeField, Tooltip("The maximum speed per second the player can reach while moving.")]
        private float _MovingSpeed = 10f;
        public float MovingSpeed { get { return _MovingSpeed; } }

        [SerializeField, Tooltip("The speed (in degrees) the player will rotate per second.")]
        private float _RotationSpeed = 15f;
        public float RotationSpeed { get { return _RotationSpeed; } }

        [SerializeField, Tooltip("The distance applied to the player when a friendly ball bumps into them.")]
        private float _BallCollisionKnockbackDistance = 1.5f;
        public float BallCollisionKnockbackDistance { get { return _BallCollisionKnockbackDistance; } }

        [SerializeField, Tooltip("The duration of the knockback applied when a friendly ball bumps into the player.")]
        private float _BallCollisionKnockbackDuration = 0.18f;
        public float BallCollisionKnockbackDuration { get { return _BallCollisionKnockbackDuration; } }

        // Equipment Properties
        [SerializeField, Tooltip("The time the ball remains attached to the shield before being released.")]
        private float _ShieldLockDuration = 0.55f;
        public float ShieldLockDuration { get { return _ShieldLockDuration; } }

        [SerializeField, Tooltip("The speed multiplier applied when the shield releases the ball.")]
        private float _ShieldReleaseSpeedMultiplier = 1.1f;
        public float ShieldReleaseSpeedMultiplier { get { return _ShieldReleaseSpeedMultiplier; } }

        [SerializeField, Tooltip("The distance applied to the player when catching a ball with the shield.")]
        private float _ShieldCatchKnockbackDistance = 1.5f;
        public float ShieldCatchKnockbackDistance { get { return _ShieldCatchKnockbackDistance; } }

        [SerializeField, Tooltip("The duration of the knockback applied when catching a ball with the shield.")]
        private float _ShieldCatchKnockbackDuration = 0.18f;
        public float ShieldCatchKnockbackDuration { get { return _ShieldCatchKnockbackDuration; } }

        // Collision Properties
        [SerializeField, Tooltip("The speed multiplier applied when redirecting a friendly ball on the player's body.")]
        private float _BallRedirectSpeedMultiplier = 1.1f;
        public float BallRedirectSpeedMultiplier { get { return _BallRedirectSpeedMultiplier; } }

        [SerializeField, Tooltip("The distance applied when colliding with another player.")]
        private float _PlayerCollisionKnockbackDistance = 0.35f;
        public float PlayerCollisionKnockbackDistance { get { return _PlayerCollisionKnockbackDistance; } }

        [SerializeField, Tooltip("The duration of the knockback applied when colliding with another player.")]
        private float _PlayerCollisionKnockbackDuration = 0.12f;
        public float PlayerCollisionKnockbackDuration { get { return _PlayerCollisionKnockbackDuration; } }

        // Ability Settings
        [SerializeField, Tooltip("Optional effect triggered when the ball is released from the shield.")]
        private PlayerShieldReleaseEffect _ShieldReleaseEffect;
        public PlayerShieldReleaseEffect ShieldReleaseEffect { get { return _ShieldReleaseEffect; } }

        [SerializeField, Tooltip("If true, the stacking will enable.")]
        private bool _IsStackingEnabled;
        public bool IsStackingEnabled { get { return _IsStackingEnabled; } }

        [SerializeField, Tooltip("Number of stacking steps.")]
        private uint _MaxStack;
        public uint MaxStack { get { return _MaxStack; } }

        [SerializeField, Tooltip("Determines the power of the player.")]
        private SpecialFeature _Power;
        public SpecialFeature Power { get { return _Power; } }

        public PlayerShieldReleaseEffect CreateShieldReleaseEffectInstance(global::Player pOwner)
        {
            if (_ShieldReleaseEffect == null)
                return null;

            PlayerShieldReleaseEffect lInstance = Instantiate(_ShieldReleaseEffect);
            lInstance.name = $"{_ShieldReleaseEffect.name} (Runtime)";
            lInstance.Initialize(pOwner, this);
            return lInstance;
        }

        //UI Settings
        [SerializeField, Tooltip("The color linked to the character in UI.")] private Color _UIColor;
        public Color UIColor { get { return _UIColor; } }

        [SerializeField, Tooltip("The image linked to the character.")] private Sprite _Image;
        public Sprite Image { get { return _Image; } }

        [SerializeField, Tooltip("The name linked to the character.")] private string _Name;
        public string Name { get { return _Name; } }

        [SerializeField, Tooltip("The passive linked to the character")] private string _PassiveDesc;
        public string PassiveDesc { get { return _PassiveDesc; } }
    }

    public enum CharacterShield { }

    public enum SpecialFeature { None, FireBall, Teleport, StunOnImpact}
}
