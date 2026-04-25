using PurrNet;
using UnityEngine;

public class QuiteGame : BaseButton
{
    protected override void OnClick()
    {
        GameManager lGameManager = GameManager.Instance;
        if (lGameManager == null)
        {
            Debug.LogError("QuiteGame: no spawned GameManager found in the active scene.");
            return;
        }

        lGameManager.Quite(InstanceHandler.NetworkManager.localPlayer);
    }
}
