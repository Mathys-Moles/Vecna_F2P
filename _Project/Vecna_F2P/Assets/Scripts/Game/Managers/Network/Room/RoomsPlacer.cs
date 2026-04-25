using PurrNet;
using PurrNet.Modules;
using System.Collections.Generic;
using UnityEngine;

public class RoomsPlacer : NetworkBehaviour
{
    private static RoomsPlacer _instance;

    public static RoomsPlacer Instance
    {
        get
        {
            if (_instance == null)
            {
                RoomsPlacer[] lInstances = FindObjectsByType<RoomsPlacer>(FindObjectsInactive.Exclude, FindObjectsSortMode.None);
                foreach (RoomsPlacer lCandidate in lInstances)
                {
                    if (lCandidate != null && lCandidate.isSpawned)
                    {
                        _instance = lCandidate;
                        break;
                    }
                }

                if (_instance == null)
                    _instance = FindFirstObjectByType<RoomsPlacer>();
            }

            return _instance;
        }
        private set => _instance = value;
    }

    [Header("Setting")] [SerializeField] private bool _canJoinPlayedGame;
    [field: SerializeField] public int MaxPlayers { get; private set; } = 1;
    [SerializeField] private string[] _playSceneName;
    [SerializeField] private string _MenuSceneName;
    [SerializeField] private bool _multiSamePlayerRooms;

    public List<Room> rooms = new();

    private void Awake()
    {
        Instance = this;
    }

    protected override void OnDestroy()
    {
        if (_instance == this)
            _instance = null;

        base.OnDestroy();
    }

    protected override void OnSpawned()
    {
        base.OnSpawned();
        networkManager.onPlayerLeft += ExitThis;
        networkManager.onPlayerLoadedScene += OnPlayerLoadedScene;
        networkManager.sceneModule.onSceneLoaded += OnSceneLoaded;
    }

    protected override void OnDespawned(bool asServer)
    {
        base.OnDespawned(asServer);

        if (networkManager != null)
        {
            networkManager.onPlayerLeft -= ExitThis;
            networkManager.onPlayerLoadedScene -= OnPlayerLoadedScene;
            networkManager.sceneModule.onSceneLoaded -= OnSceneLoaded;
        }
    }

    private void ExitThis(PlayerID player, bool asServer)
    {
        ExitRoom(player);
    }

    [ServerRpc(requireOwnership: false)]
    public void JoinRoom(PlayerID pPId, int pSelectedCharacter, RPCInfo pInfo = default)
    {
        PlayerID lPlayerId = pInfo.sender.isServer && !pPId.isServer ? pPId : pInfo.sender;
        if (lPlayerId.isServer)
        {
            Debug.LogWarning("server can't join a game");
            return;
        }

        if (_multiSamePlayerRooms && PlayerIsInRoom(lPlayerId))
            return;

        Room lRoom = GetGoodRoom();
        if (lRoom.isFull)
        {
            JoinRoom(lPlayerId, pSelectedCharacter);
            return;
        }

        lRoom.players.Add(lPlayerId);
        lRoom.selectedCharacters[lPlayerId] = pSelectedCharacter;

        if (lRoom.isFull)
            TryLaunchRoom(lRoom);
    }

    [ServerRpc(requireOwnership: false)]
    public void ExitRoom(PlayerID pPId, RPCInfo pInfo = default)
    {
        PlayerID lPlayerId = pInfo.sender.isServer && !pPId.isServer ? pPId : pInfo.sender;
        Room lRoom = GetPlayerRoom(lPlayerId);
        if (lRoom == null)
            return;

        lRoom.players.Remove(lPlayerId);
        lRoom.selectedCharacters.Remove(lPlayerId);
        lRoom.loadedPlayers.Remove(lPlayerId);

        if (lRoom.isPlaying)
        {
            DespawnPlayer(lPlayerId);

            ScenePlayersModule lScenePlayers = networkManager.GetModule<ScenePlayersModule>(true);
            lScenePlayers.MovePlayerToSingleScene(lPlayerId, SceneLoader._menuSceneID);
        }

        if (!lRoom.isEmpty)
            return;

        rooms.Remove(lRoom);
        networkManager.sceneModule.UnloadSceneAsync(lRoom.SceneID);
    }

    private void TryLaunchRoom(Room pRoom)
    {
        pRoom.isPlaying = true;

        if (!networkManager.sceneModule.TryGetSceneState(pRoom.SceneID, out var lSceneState) || !lSceneState.scene.isLoaded)
            return;

        LaunchRoom(pRoom);
    }

    private void LaunchRoom(Room pRoom)
    {
        ScenePlayersModule lScenePlayers = networkManager.GetModule<ScenePlayersModule>(true);
        for (int i = 0; i < pRoom.players.Count; i++)
            lScenePlayers.MovePlayerToSingleScene(pRoom.players[i], pRoom.SceneID);
    }

    private void OnSceneLoaded(SceneID pSceneID, bool asServer)
    {
        if (!asServer)
            return;

        for (int i = 0; i < rooms.Count; i++)
        {
            Room lRoom = rooms[i];
            if (lRoom.SceneID != pSceneID || !lRoom.isPlaying)
                continue;

            LaunchRoom(lRoom);
        }
    }

    private void OnPlayerLoadedScene(PlayerID pPlayerID, SceneID pSceneID, bool asServer)
    {
        if (!asServer || !TryGetRoomByScene(pSceneID, out Room lRoom) || !lRoom.isPlaying)
            return;

        if (!lRoom.players.Contains(pPlayerID) || lRoom.playersSpawned || !lRoom.loadedPlayers.Add(pPlayerID))
            return;

        if (lRoom.loadedPlayers.Count >= lRoom.players.Count)
            TrySpawnRoomPlayers(lRoom);
    }

    private void TrySpawnRoomPlayers(Room pRoom)
    {
        if (pRoom == null || pRoom.playersSpawned)
            return;

        if (!networkManager.sceneModule.TryGetSceneState(pRoom.SceneID, out var lSceneState))
        {
            Debug.LogWarning($"[RoomsPlacer] Missing scene state for room {pRoom.id}.");
            return;
        }

        if (!lSceneState.scene.isLoaded)
            return;

        if (!TryGetSpawnerManager(pRoom.SceneID, out SpawnerManager lSpawnerManager))
        {
            Debug.LogWarning($"[RoomsPlacer] No SpawnerManager found in scene {lSceneState.scene.name}.");
            return;
        }

        lSpawnerManager.SpawnPlayers(pRoom.players, this);
        pRoom.playersSpawned = true;
    }

    private bool TryGetSpawnerManager(SceneID pSceneID, out SpawnerManager pSpawnerManager)
    {
        pSpawnerManager = null;
        if (!networkManager.sceneModule.TryGetSceneState(pSceneID, out var lSceneState))
            return false;

        SpawnerManager[] lSpawnerManagers = FindObjectsByType<SpawnerManager>(FindObjectsInactive.Include, FindObjectsSortMode.None);
        for (int i = 0; i < lSpawnerManagers.Length; i++)
        {
            if (lSpawnerManagers[i].gameObject.scene != lSceneState.scene)
                continue;

            pSpawnerManager = lSpawnerManagers[i];
            return true;
        }

        return false;
    }

    private Room GetGoodRoom()
    {
        for (int i = 0; i < rooms.Count; i++)
        {
            if (rooms[i].isFull || (!_canJoinPlayedGame && rooms[i].isPlaying))
                continue;

            return rooms[i];
        }

        string lSceneToLoad = _playSceneName[Random.Range(0, _playSceneName.Length)];
        int lBuildIndex = UnityEngine.SceneManagement.SceneUtility.GetBuildIndexByScenePath(lSceneToLoad);

        if (lBuildIndex >= 0)
            networkManager.sceneModule.LoadSceneAsync(
                lBuildIndex,
                new PurrSceneSettings { mode = UnityEngine.SceneManagement.LoadSceneMode.Additive, isPublic = false });
        else
            networkManager.sceneModule.LoadSceneAsync(
                lSceneToLoad,
                new PurrSceneSettings { mode = UnityEngine.SceneManagement.LoadSceneMode.Additive, isPublic = false });

        return CreateRoom();
    }

    private Room CreateRoom()
    {
        Room lRoom = new()
        {
            id = UniqueIndex.NewIndex,
            maxPlayer = MaxPlayers,
            SceneID = networkManager.sceneModule.lastSceneId,
        };

        rooms.Add(lRoom);
        return lRoom;
    }

    private bool PlayerIsInRoom(PlayerID pPID)
    {
        for (int i = 0; i < rooms.Count; i++)
            if (rooms[i].players.Contains(pPID))
                return true;
        return false;
    }

    private Room GetPlayerRoom(PlayerID pPID)
    {
        for (int i = 0; i < rooms.Count; i++)
            if (rooms[i].players.Contains(pPID))
                return rooms[i];
        return null;
    }

    public bool TryGetSelectedCharacter(PlayerID pPID, out int pSelectedCharacter)
    {
        Room lRoom = GetPlayerRoom(pPID);
        if (lRoom != null && lRoom.selectedCharacters.TryGetValue(pPID, out pSelectedCharacter))
            return true;

        pSelectedCharacter = 0;
        Debug.LogWarning($"[RoomsPlacer] SelectedCharacter missing for player {pPID}, fallback to 0");
        return false;
    }

    public bool TryGetRoomByScene(SceneID pSceneID, out Room pRoom)
    {
        for (int i = 0; i < rooms.Count; i++)
        {
            if (rooms[i].SceneID != pSceneID)
                continue;

            pRoom = rooms[i];
            return true;
        }

        pRoom = null;
        return false;
    }

    private void DespawnPlayer(PlayerID pPlayerID)
    {
        Player[] lPlayers = FindObjectsByType<Player>(FindObjectsInactive.Include, FindObjectsSortMode.None);
        for (int i = 0; i < lPlayers.Length; i++)
        {
            if (lPlayers[i].PlayerID != pPlayerID)
                continue;

            Destroy(lPlayers[i].gameObject);
            return;
        }
    }
}

public static class UniqueIndex
{
    private static int _index;

    public static int NewIndex
    {
        get
        {
            _index++;
            return _index;
        }
    }
}
