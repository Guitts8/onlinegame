using Game.Core.Pooling;
using NUnit.Framework;
using UnityEngine;

namespace Game.Tests
{
    public class ComponentPoolTests
    {
        private PoolableProbe _prefab;
        private Transform _parent;
        private ComponentPool<PoolableProbe> _pool;

        [SetUp]
        public void SetUp()
        {
            _prefab = new GameObject("PoolPrefab").AddComponent<PoolableProbe>();
            _parent = new GameObject("PoolParent").transform;
            _pool = new ComponentPool<PoolableProbe>(_prefab, _parent, defaultCapacity: 4, maxSize: 8);
        }

        [TearDown]
        public void TearDown()
        {
            // Destroying the parent also destroys every pooled instance under it.
            Object.DestroyImmediate(_parent.gameObject);
            Object.DestroyImmediate(_prefab.gameObject);
        }

        [Test]
        public void Get_ReturnsActiveInstanceAtRequestedPose()
        {
            var position = new Vector3(1f, 2f, 3f);
            var rotation = Quaternion.Euler(0f, 90f, 0f);

            PoolableProbe item = _pool.Get(position, rotation);

            Assert.IsTrue(item.gameObject.activeSelf);
            Assert.AreEqual(position, item.transform.position);
            Assert.That(Quaternion.Angle(rotation, item.transform.rotation), Is.LessThan(0.01f));
            Assert.AreEqual(1, _pool.CountActive);
        }

        [Test]
        public void Get_CallsOnSpawnedOnce()
        {
            PoolableProbe item = _pool.Get(Vector3.zero, Quaternion.identity);
            Assert.AreEqual(1, item.SpawnedCount);
        }

        [Test]
        public void Release_DeactivatesAndCallsOnDespawned()
        {
            PoolableProbe item = _pool.Get(Vector3.zero, Quaternion.identity);

            _pool.Release(item);

            Assert.IsFalse(item.gameObject.activeSelf);
            Assert.AreEqual(1, item.DespawnedCount);
            Assert.AreEqual(0, _pool.CountActive);
            Assert.AreEqual(1, _pool.CountInactive);
        }

        [Test]
        public void GetAfterRelease_ReusesTheSameInstance()
        {
            PoolableProbe first = _pool.Get(Vector3.zero, Quaternion.identity);
            _pool.Release(first);

            PoolableProbe second = _pool.Get(Vector3.one, Quaternion.identity);

            Assert.AreSame(first, second);
            Assert.AreEqual(2, second.SpawnedCount);
        }

        [Test]
        public void Prewarm_CreatesInactiveInstancesWithoutCallbacks()
        {
            _pool.Prewarm(3);

            Assert.AreEqual(0, _pool.CountActive);
            Assert.AreEqual(3, _pool.CountInactive);
            foreach (Transform child in _parent)
            {
                var probe = child.GetComponent<PoolableProbe>();
                Assert.IsFalse(child.gameObject.activeSelf);
                Assert.AreEqual(0, probe.SpawnedCount);
                Assert.AreEqual(0, probe.DespawnedCount);
            }
        }
    }
}
