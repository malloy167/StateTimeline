namespace StateTimeline.Runtime.Config
{
    /// <summary>
    /// Built-in action identifiers used by window dispatch.
    /// You can extend or replace this strategy based on project needs.
    /// </summary>
    public enum WindowActionType
    {
        /// <summary>
        /// No action. Window entry is treated as inert.
        /// </summary>
        None = 0,

        /// <summary>
        /// Attack hitbox active window.
        /// </summary>
        AttackHitbox = 1,

        /// <summary>
        /// Dodge invincibility window.
        /// </summary>
        DodgeInvincible = 2,

        /// <summary>
        /// Dodge cancel-allowed window.
        /// </summary>
        DodgeCancelable = 3,

        /// <summary>
        /// Jump invincibility window.
        /// </summary>
        JumpInvincible = 4,
    }
}
