using PurrNet;
using UnityEngine.SceneManagement;

public class PlayerRoomHandler : PlayerIdentity<PlayerRoomHandler>
{
    [TargetRpc]
    public void ReturnToMenu(PlayerID target, string menuSceneName)
    {
        SceneManager.LoadScene(menuSceneName);
    }
}
