using Com.IsartDigital.F2P.Player.PlayerProfiles;
using UnityEngine;

public class ArchetypeHolder : MonoBehaviour
{
    [SerializeField] public Player[] playerArchetypes;

    private static ArchetypeHolder _Instance;
    public static ArchetypeHolder instance { get { return _Instance; } }
    private void Awake()
    {
        if (_Instance)
        {
            Destroy(gameObject);
            return;
        }
        _Instance = this;
    }

    public PlayerArchitecture SelectArchetype(int pIndex)
    {
        if (pIndex > playerArchetypes.Length-1) return playerArchetypes[0].Profile;
        return playerArchetypes[pIndex].Profile;
    }

    public Player SelectPlayer(int pIndex)
    {
        if (pIndex > playerArchetypes.Length - 1) return playerArchetypes[0];
        return playerArchetypes[pIndex];
    }
}
