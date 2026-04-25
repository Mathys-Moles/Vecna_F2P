using System.Collections.Generic;
using UnityEngine;

public class SingleSystem : MonoBehaviour
{
    private static readonly List<SingleSystem> _instances = new();

    [SerializeField] public int value;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetInstances() => _instances.Clear();

    private void Awake() => Set(value);

    private void OnDestroy() => _instances.Remove(this);

    private bool GetIfContained(int pValue)
    {
        _instances.RemoveAll(system => system == null);

        foreach (SingleSystem system in _instances)
        {
            if (system == this)
                continue;

            if (system.value == pValue) return true;
        }
        return false;
    }

    private void Set(int pValue)
    {
        if (GetIfContained(pValue))
        {
            Destroy(gameObject);
            return;
        }

        if (!_instances.Contains(this))
            _instances.Add(this);
    }
}
