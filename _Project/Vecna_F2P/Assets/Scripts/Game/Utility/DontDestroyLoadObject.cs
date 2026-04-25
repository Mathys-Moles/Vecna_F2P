using PurrNet;
using UnityEngine;

public class DontDestroyLoadObject : MonoBehaviour
{
    private void Awake()
    {
        // Network scene objects must stay in their tracked scene so PurrNet can spawn them.
        if (TryGetComponent<NetworkIdentity>(out _))
            return;

        DontDestroyOnLoad(gameObject);
    }
}
