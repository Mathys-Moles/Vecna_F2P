using UnityEngine;

namespace Com.IsartDigital.F2P.Network.Data
{
    public class UserData : DataBase
    {
        public int xp;
        public int xpGoal;
        public int level; //Level XP required formula: 10 * (1 + level/10)
        public string name;
        public int credits;
        public int equippedCharacter; //Use the number of the class

        public bool HasPlayedBefore; //Use for FTUE start and equipping base class

        public bool[] UnlockedCharacters; //Each character is a number here, first one is fireball (always unlocked)
        public bool[] UnlockedCosmetic;
    }
}
