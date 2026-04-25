using PurrNet;
using UnityEngine;

public class JoinRoomButton : BaseButton
{
    protected override void OnClick()
    {
        RoomsPlacer lRoomsPlacer = RoomsPlacer.Instance;
        if (lRoomsPlacer == null)
        {
            Debug.LogError("JoinRoomButton: no spawned RoomsPlacer found in the active scene.");
            return;
        }

        if (!InstanceHandler.NetworkManager.isLocalPlayerReady)
        {
            Debug.LogError("JoinRoomButton: local player is not ready yet.");
            return;
        }

        if (UserDataManager.instance == null || !UserDataManager.instance.IsReady)
        {
            Debug.LogError("JoinRoomButton: user data is not ready yet.");
            return;
        }

        int lSelectedCharacter = UserDataManager.instance.GetCharacter();
        lRoomsPlacer.JoinRoom(InstanceHandler.NetworkManager.localPlayer, lSelectedCharacter);
    }
}
