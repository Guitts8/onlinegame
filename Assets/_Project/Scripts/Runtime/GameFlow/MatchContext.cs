using Game.Core.Events;
using UnityEngine;

namespace Game.GameFlow
{
    /// <summary>
    /// Composition root of a match: owns the objects every system shares and hands them out.
    /// Systems receive this component through a serialized reference in the Inspector,
    /// which keeps dependencies visible instead of hidden behind a singleton.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class MatchContext : MonoBehaviour
    {
        private GameEvents _events;

        // Created on first access, so a system can subscribe in its own Awake or OnEnable
        // without depending on script execution order.
        public GameEvents Events => _events ??= new GameEvents();
    }
}
