using PurrNet;
using UnityEngine;

public class ExitRoomButton : BaseButton
{
    protected override void OnClick()
    {
        RoomsPlacer lRoomsPlacer = RoomsPlacer.Instance;
        if (lRoomsPlacer == null)
        {
            Debug.LogError("ExitRoomButton: no spawned RoomsPlacer found in the active scene.");
            return;
        }

        lRoomsPlacer.ExitRoom(InstanceHandler.NetworkManager.localPlayer);
        Debug.Log("Press exit");
    }
}
