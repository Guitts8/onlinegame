namespace Game.Core.Pooling
{
    /// <summary>
    /// Optional callbacks for pooled components. A pooled object is reused, not recreated,
    /// so it must reset its own state here instead of relying on Awake or Start.
    /// </summary>
    public interface IPoolable
    {
        /// <summary>Called after the object is placed and activated.</summary>
        void OnSpawned();

        /// <summary>Called right before the object is deactivated and returned to the pool.</summary>
        void OnDespawned();
    }
}
