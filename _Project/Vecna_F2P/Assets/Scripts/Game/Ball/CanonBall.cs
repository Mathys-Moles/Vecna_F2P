using PurrNet;
using UnityEngine;

public class CanonBall : NetworkBehaviour
{
    [Header("Settings")] [SerializeField] private GameObject ballPrefab;
    [SerializeField] private Transform spawnPoint;

    private static CanonBall _lastTicked;

    [ContextMenu("Spawn Ball")]
    public void SpawnBall(Transform pParent)
    {
        if (!isServer) return;

        Vector3 lPos = spawnPoint != null ? spawnPoint.position : transform.position;
        Quaternion lRot = spawnPoint != null ? spawnPoint.rotation : transform.rotation;

        LogicBall lBall = Instantiate(ballPrefab, lPos, lRot, pParent).GetComponent<LogicBall>();
        networkManager.Spawn(lBall.gameObject);
    }

    [ServerRpc]
    public void FireServer(Transform pParent)
    {
        SpawnBall(pParent);
    }

    //[ObserversRpc]
    public void TickEffect()
    {
        _lastTicked?.UnTickEffect();
        GetComponent<Renderer>().material.color = Color.red;
        _lastTicked = this;
    }

   // [ObserversRpc]
    public void UnTickEffect()
    {
        GetComponent<Renderer>().material.color = Color.white;
    }
}