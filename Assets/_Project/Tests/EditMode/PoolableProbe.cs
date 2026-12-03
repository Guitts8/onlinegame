using Game.Core.Pooling;
using UnityEngine;

namespace Game.Tests
{
    /// <summary>Test-only component that counts the pool callbacks it receives.</summary>
    public class PoolableProbe : MonoBehaviour, IPoolable
    {
        public int SpawnedCount { get; private set; }
        public int DespawnedCount { get; private set; }

        public void OnSpawned() => SpawnedCount++;
        public void OnDespawned() => DespawnedCount++;
    }
}
