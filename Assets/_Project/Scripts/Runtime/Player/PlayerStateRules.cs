namespace Game.Player
{
    /// <summary>The single table of which state may follow which. Pure, so every rule is unit tested.</summary>
    public static class PlayerStateRules
    {
        public static bool CanTransition(PlayerState from, PlayerState to)
        {
            switch (from)
            {
                case PlayerState.Normal:
                    return to == PlayerState.Dashing;
                case PlayerState.Dashing:
                    return to == PlayerState.Normal;
                default:
                    return false;
            }
        }
    }
}
