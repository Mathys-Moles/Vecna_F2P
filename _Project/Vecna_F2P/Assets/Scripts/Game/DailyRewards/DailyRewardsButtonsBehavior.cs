using TMPro;
using UnityEngine;

//Author: Clément DUCROQUET

namespace Com.IsartDigital.F2P.DailyRewards
{
    public class DailyRewardsButtonsBehavior : MonoBehaviour
    {
        [SerializeField]
        private Transform lDailyRewardsMenu;

        [SerializeField]
        private string _CoinsTextSuffix;

        private bool _Claimed;

        public void CloseAction()
        {
            if (!_Claimed)
            {
                _Claimed = true;
                ClaimAction();
            }

            DestroyMenu();
        }

        public void ClaimAction()
        {
            _Claimed = true;

            //Collects money, refreshes text displayer.
            RewardsChecker lRewardsChecker = RewardsChecker.GetInstance();
            int lValue = lRewardsChecker.RewardValues[lRewardsChecker.ClampedDay];

            UserDataManager.instance.CreditChange(lValue);

            DestroyMenu();
        }

        private void DestroyMenu()
        {
            Destroy(lDailyRewardsMenu.gameObject);
        }
    }
}