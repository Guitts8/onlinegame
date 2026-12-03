using UnityEngine;
using UnityEngine.Pool;

namespace Game.Core.Pooling
{
    /// <summary>
    /// Reuses instances of a prefab instead of instantiating and destroying them,
    /// which avoids garbage-collector spikes when many enemies, projectiles or effects come and go.
    /// Wraps Unity's <see cref="ObjectPool{T}"/> and adds placement and <see cref="IPoolable"/> callbacks.
    /// </summary>
    public sealed class ComponentPool<T> where T : Component
    {
        private readonly T _prefab;
        private readonly Transform _parent;
        private readonly ObjectPool<T> _pool;

        public ComponentPool(T prefab, Transform parent, int defaultCapacity, int maxSize)
        {
            _prefab = prefab;
            _parent = parent;
            // The double-release check scans the pool on every release, so it only runs in development builds.
            _pool = new ObjectPool<T>(
                CreateInstance,
                actionOnGet: null,
                actionOnRelease: OnRelease,
                actionOnDestroy: DestroyInstance,
                collectionCheck: Debug.isDebugBuild,
                defaultCapacity: defaultCapacity,
                maxSize: maxSize);
        }

        public int CountActive => _pool.CountActive;
        public int CountInactive => _pool.CountInactive;

        /// <summary>Creates instances ahead of time, so the first wave does not pay for them mid-fight.</summary>
        /// <remarks>
        /// Goes through Get and Release so the pool's active and inactive counts stay correct.
        /// Allocates a temporary array, which is fine because prewarming happens at load time.
        /// </remarks>
        public void Prewarm(int count)
        {
            var items = new T[count];
            for (int i = 0; i < count; i++)
            {
                items[i] = _pool.Get();
            }
            for (int i = 0; i < count; i++)
            {
                _pool.Release(items[i]);
            }
        }

        public T Get(Vector3 position, Quaternion rotation)
        {
            T item = _pool.Get();
            // Placed before activation, so OnEnable on the instance already sees its final position.
            item.transform.SetPositionAndRotation(position, rotation);
            item.gameObject.SetActive(true);
            if (item is IPoolable poolable) poolable.OnSpawned();
            return item;
        }

        public void Release(T item) => _pool.Release(item);

        private T CreateInstance()
        {
            T item = Object.Instantiate(_prefab, _parent);
            item.gameObject.SetActive(false);
            return item;
        }

        private static void OnRelease(T item)
        {
            // Only an active instance was spawned; prewarmed instances return without ever being used.
            if (!item.gameObject.activeSelf) return;

            if (item is IPoolable poolable) poolable.OnDespawned();
            item.gameObject.SetActive(false);
        }

        private static void DestroyInstance(T item) => Object.Destroy(item.gameObject);
    }
}
