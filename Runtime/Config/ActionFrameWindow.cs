using System;

namespace StateTimeline.Runtime.Config
{
    /// <summary>
    /// Serializable window entry used by <see cref="StateWindowConfig"/>.
    /// Represents one logic window on the state timeline.
    /// </summary>
    [Serializable]
    public struct ActionFrameWindow
    {
        /// <summary>
        /// Enables or disables this window entry.
        /// Disabled windows are ignored at runtime.
        /// </summary>
        public bool enabled;

        /// <summary>
        /// Display name shown in editor timeline UI.
        /// </summary>
        public string name;

        /// <summary>
        /// Semantic action marker consumed by runtime state logic.
        /// </summary>
        public WindowActionType actionType;

        /// <summary>
        /// Inclusive frame interval of this window.
        /// </summary>
        public FrameRange range;
    }
}
