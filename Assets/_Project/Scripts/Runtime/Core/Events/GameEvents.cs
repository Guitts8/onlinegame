using System;

namespace Game.Core.Events
{
    /// <summary>
    /// The match-wide event hub: dawn, waves, kills, player hits, combo changes.
    /// One instance per match, created by <c>MatchContext</c> and handed to the systems that need it,
    /// so there is no global static state to reset between runs or between Play sessions.
    /// </summary>
    /// <remarks>
    /// Convention for every event added here:
    /// <list type="bullet">
    /// <item>A typed C# event (<c>event Action&lt;TArgs&gt;</c>, or plain <c>Action</c> when there is nothing to carry),
    /// so "Find all references" shows every listener.</item>
    /// <item>A <c>Raise...</c> method next to it, the only place that invokes the event.</item>
    /// <item>Payloads are small <c>readonly struct</c>s, so raising an event never allocates.</item>
    /// </list>
    /// Events are added in the step that first raises them, never ahead of time.
    /// </remarks>
    public sealed class GameEvents
    {
        /// <summary>The player lost health. Raised before <see cref="PlayerDied"/> on a lethal hit.</summary>
        public event Action<PlayerDamagedArgs> PlayerDamaged;

        /// <summary>The player died. Carries no payload: listeners only need to know that it happened.</summary>
        public event Action PlayerDied;

        public void RaisePlayerDamaged(in PlayerDamagedArgs args) => PlayerDamaged?.Invoke(args);

        public void RaisePlayerDied() => PlayerDied?.Invoke();
    }
}
