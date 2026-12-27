namespace Game.Player
{
    /// <summary>
    /// What the player is doing. Only the states in use exist; Attacking and Grabbed
    /// are added in the steps that introduce them.
    /// </summary>
    public enum PlayerState
    {
        Normal,
        Dashing,
        Dead,
    }
}
