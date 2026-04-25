using System.Collections.Generic;
using PurrNet;
using UnityEngine;

[AddComponentMenu("Game/Spawner Manager")]
public class SpawnerManager : MonoBehaviour
{
    [SerializeField, HideInInspector] private NetworkIdentity playerPrefab;
    [SerializeField] public GameObject _playerPrefab;
    [SerializeField] private List<Transform> spawnPoints = new();

    private int _currentSpawnPoint;

    private void Awake()
    {
        CleanupSpawnPoints();
    }

    private void OnValidate()
    {
        if (playerPrefab)
        {
            _playerPrefab = playerPrefab.gameObject;
            playerPrefab = null;
        }

        CleanupSpawnPoints();
    }

    public void SpawnPlayers(IReadOnlyList<PlayerID> pPlayers, RoomsPlacer pRoomsPlacer)
    {
        if (pPlayers == null)
        {
            Debug.LogWarning("[SpawnerManager] SpawnPlayers called with null players list");
            return;
        }

        for (int i = 0; i < pPlayers.Count; i++)
            SpawnPlayer(pPlayers[i], pRoomsPlacer);
    }

    private void SpawnPlayer(PlayerID pPlayerID, RoomsPlacer pRoomsPlacer)
    {
        Player lPrefab = ResolvePlayerPrefab(pPlayerID, pRoomsPlacer);
        if (lPrefab == null)
        {
            Debug.LogError($"[SpawnerManager] No player prefab found for player {pPlayerID}.");
            return;
        }

        SpawnPoint lSpawnPoint = GetNextSpawnPoint(lPrefab.gameObject);
        Player lPlayerInstance = UnityProxy.Instantiate(lPrefab, lSpawnPoint.position, lSpawnPoint.rotation, gameObject.scene);
        lPlayerInstance.GiveOwnership(pPlayerID);
    }

    private Player ResolvePlayerPrefab(PlayerID pPlayerID, RoomsPlacer pRoomsPlacer)
    {
        int lCharacterIndex = 0;
        if (pRoomsPlacer != null)
            pRoomsPlacer.TryGetSelectedCharacter(pPlayerID, out lCharacterIndex);

        if (ArchetypeHolder.instance != null)
        {
            Player lSelectedPlayer = ArchetypeHolder.instance.SelectPlayer(lCharacterIndex);
            if (lSelectedPlayer != null)
                return lSelectedPlayer;
        }
        else
        {
            Debug.LogWarning("[SpawnerManager] ArchetypeHolder.instance is NULL.");
        }

        if (_playerPrefab != null && _playerPrefab.TryGetComponent(out Player lFallbackPlayer))
        {
            Debug.LogWarning($"[SpawnerManager] Using fallback player prefab '{lFallbackPlayer.name}' for player {pPlayerID}.");
            return lFallbackPlayer;
        }

        return null;
    }

    private SpawnPoint GetNextSpawnPoint(GameObject pPrefab)
    {
        CleanupSpawnPoints();

        if (spawnPoints.Count > 0)
        {
            Transform lSpawnPoint = spawnPoints[_currentSpawnPoint];
            _currentSpawnPoint = (_currentSpawnPoint + 1) % spawnPoints.Count;
            return new SpawnPoint
            {
                position = lSpawnPoint.position,
                rotation = lSpawnPoint.rotation
            };
        }

        Debug.LogWarning($"[SpawnerManager] No configured spawn points, using prefab transform for '{pPrefab.name}'.");
        pPrefab.transform.GetPositionAndRotation(out Vector3 lPosition, out Quaternion lRotation);
        return new SpawnPoint
        {
            position = lPosition,
            rotation = lRotation
        };
    }

    private void CleanupSpawnPoints()
    {
        for (int i = spawnPoints.Count - 1; i >= 0; i--)
        {
            if (spawnPoints[i] != null)
                continue;

            spawnPoints.RemoveAt(i);
        }
    }
}
