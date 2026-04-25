using System.Collections;
using System.Threading.Tasks;
using PurrNet;
using PurrNet.Modules;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneLoader : NetworkBehaviour
{
    [SerializeField] private string _sceneName;
    public static SceneID _menuSceneID;
    [SerializeField] private string _MenuSceneName;
    [SerializeField] private GameObject[] _destroy;
    private ProgressionData _progressionData;
    [SerializeField] private string _FTUESceneName;
    public bool ftue = true;
    public void SetFtue(bool ftueB) => ftue = ftueB;
    protected override void OnSpawned()
    {
        base.OnSpawned();

        if (isServer)
        {
            networkManager.sceneModule.LoadSceneAsync(
                UnityEngine.SceneManagement.SceneUtility
                    .GetBuildIndexByScenePath(_MenuSceneName),
                new PurrSceneSettings { mode = UnityEngine.SceneManagement.LoadSceneMode.Additive, isPublic = false });
            _menuSceneID = networkManager.sceneModule.lastSceneId;
        }
        else
        {
            GetComponent<NetworkIdentity>().RemoveOwnership();
            if(!ftue)PlaceOnMenu(InstanceHandler.NetworkManager.localPlayer);
            else PlaceOnFTUEx(InstanceHandler.NetworkManager.localPlayer);
        }

    }
    private IEnumerator MyRoutine()
    {
        Task task = GetData();
        yield return new WaitUntil(() => task.IsCompleted);
        if (task.IsFaulted)
            Debug.LogError(task.Exception);


     
    }
    private async Task GetData()
    {
        _progressionData = await DataManager.Get<ProgressionData>();
        Debug.Log(_progressionData.FTUEisFinished);
    }

    [ServerRpc]
    private void PlaceOnMenu(PlayerID pPId)
    {
        ScenePlayersModule scenePlayers = networkManager.GetModule<ScenePlayersModule>(true);
        scenePlayers.MovePlayerToSingleScene(pPId, _menuSceneID);
        Debug.Log(pPId + " is Placed " + _menuSceneID);
    }

    public static SceneID ftueSceneID;
    [ServerRpc]
    private void PlaceOnFTUEx(PlayerID pPId)
    {
    
        AsyncOperation  op = networkManager.sceneModule.LoadSceneAsync(
            UnityEngine.SceneManagement.SceneUtility
                .GetBuildIndexByScenePath(_FTUESceneName),
            new PurrSceneSettings { mode = UnityEngine.SceneManagement.LoadSceneMode.Additive, isPublic = false });
      StartCoroutine(WaitForSceneLoad(op, pPId));
    }

    private IEnumerator WaitForSceneLoad(AsyncOperation op, PlayerID pPId)
    {
        yield return op;
        ftueSceneID = networkManager.sceneModule.lastSceneId;
        ScenePlayersModule scenePlayers = networkManager.GetModule<ScenePlayersModule>(true);
        scenePlayers.MovePlayerToSingleScene(pPId, networkManager.sceneModule.lastSceneId);
    }
}
