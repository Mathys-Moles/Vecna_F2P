using UnityEngine;

namespace Com.IsartDigital.F2P.Player.PlayerProfiles
{
    public abstract class PlayerShieldReleaseEffect : ScriptableObject
    {
        protected global::Player Owner { get; private set; }
        protected PlayerArchitecture Archetype { get; private set; }

        public void Initialize(global::Player pOwner, PlayerArchitecture pArchetype)
        {
            Owner = pOwner;
            Archetype = pArchetype;
            OnInitialized();
        }

        public void Trigger(global::Shield pShield, global::LogicBall pBall)
        {
            if (Owner == null || pShield == null || pBall == null)
                return;

            OnBallReleased(pShield, pBall);
        }

        protected virtual void OnInitialized() { }

        protected abstract void OnBallReleased(global::Shield pShield, global::LogicBall pBall);
    }
}
