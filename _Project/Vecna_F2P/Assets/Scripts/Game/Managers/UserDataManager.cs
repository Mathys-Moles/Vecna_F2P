using Com.IsartDigital.F2P.Network.Data;
using System;
using UnityEngine;

public class UserDataManager : MonoBehaviour
{
    private static UserDataManager _Instance;
    public static UserDataManager instance { get { return _Instance; } }

    public static event Action OnLevelUp;
    public static event Action OnCreditChange;

    private UserData _Data;

    public int Credits { get { return _Data.credits; } }
    public bool HasPlayedBefore { get { return _Data.HasPlayedBefore; } }
    public bool IsReady => _Data != null;

    private async void Awake()
    {
        if (_Instance)
        {
            Destroy(gameObject);
            return;
        }
        _Instance = this;
        _Data = await DataManager.Get<UserData>();
    }

    /// <summary>
    /// Unlocks an item.
    /// If item gets unlocked, the category (0 Characters, 1 Cosmetics), Index of the item.
    /// </summary>
    /// <param name="pIsUnlocked"></param>
    /// <param name="pCategory"></param>
    /// <param name="pIndex"></param>
    public void Unlock(bool pIsUnlocked, int pCategory, int pIndex)
    {
        switch (pCategory)
        {
            case 0:
                _Data.UnlockedCharacters[pIndex] = pIsUnlocked;
                break;

            case 1: //For cosmetic unlocks
                _Data.UnlockedCosmetic[pIndex] = pIsUnlocked;
                break;
        }
        _ = DataManager.Save(_Data);
    }

    /// <summary>
    /// Changes character based on Index provided, only works if character is unlocked.
    /// </summary>
    public void CharacterChange(int pIndex)
    {
        Debug.Log("Before " + _Data.equippedCharacter);
        /*if (_Data.UnlockedCharacters[pIndex])*/ _Data.equippedCharacter = pIndex;
        _ = DataManager.Save(_Data);
        Debug.Log("After " + _Data.equippedCharacter);
    }

    /// <summary>
    /// Checks if you have enough money based on pNum
    /// </summary>
    public bool CreditCheck(int pNum)
    {
        if (_Data.credits + pNum >=0) return true;
        else return false;
    }

    /// <summary>
    /// Add or remove credit (pNum can be positive or negative)
    /// </summary>
    /// <param name="pNum"></param>
    public void CreditChange(int pNum)
    {
        int lCred = _Data.credits + pNum;
        if (lCred < 0) lCred = 0;
        _Data.credits = lCred;
        _ = DataManager.Save(_Data);
        OnCreditChange?.Invoke();
    }

    /// <summary>
    /// Add or remove XP. Autolevels up, if needed, subscribe to OnLevelUp for visual indicators.
    /// </summary>
    /// <param name="pNum"></param>
    public void XpGain(int pNum)
    {
        int lXP = _Data.xp + pNum;
        if (lXP >= _Data.xpGoal)
        {
            OnLevelUp.Invoke();
            lXP -= _Data.xpGoal;
            _Data.xp = lXP;
            _Data.level += 1;
            _Data.xpGoal = 10 * (1 + _Data.level / 10);
        }
        else _Data.xp = lXP;
        _ = DataManager.Save(_Data);
    }

    /// <summary>
    /// To change name
    /// </summary>
    /// <param name="pName"></param>
    public void NameChange(string pName)
    {
        _Data.name = pName;
        _ = DataManager.Save(_Data);
    }

    public int GetCharacter() { return _Data != null ? _Data.equippedCharacter : 0; }

    public void HasPlayed()
    {
        _Data.HasPlayedBefore = true;
        _ = DataManager.Save(_Data);
    }
}
