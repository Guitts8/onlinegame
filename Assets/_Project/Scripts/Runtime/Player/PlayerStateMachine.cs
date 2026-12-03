using UnityEngine;

namespace Game.Player
{
    /// <summary>
    /// Holds the player's current state. Components ask it before acting (can I dash now?) and every change
    /// goes through <see cref="PlayerStateRules"/>, so the rules live in one place instead of in scattered bools.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class PlayerStateMachine : MonoBehaviour
    {
        public PlayerState Current { get; private set; } = PlayerState.Normal;

        public bool CanEnter(PlayerState next) => PlayerStateRules.CanTransition(Current, next);

        public bool TryEnter(PlayerState next)
        {
            if (!CanEnter(next)) return false;
            Current = next;
            return true;
        }
    }
}
