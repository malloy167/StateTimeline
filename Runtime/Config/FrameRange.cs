using System;
using UnityEngine;

namespace StateTimeline.Runtime.Config
{
    /// <summary>
    /// Inclusive frame range used by timeline windows.
    /// Both boundaries are frame indices in state-local frame space.
    /// </summary>
    [Serializable]
    public struct FrameRange
    {
        [Min(1)] [SerializeField] private int startFrame;
        [Min(1)] [SerializeField] private int endFrame;

        /// <summary>
        /// Raw configured start frame (before sorting).
        /// </summary>
        public int StartFrame => startFrame;

        /// <summary>
        /// Raw configured end frame (before sorting).
        /// </summary>
        public int EndFrame => endFrame;

        /// <summary>
        /// Lower boundary of the range after ordering.
        /// </summary>
        public int MinFrame => Mathf.Min(startFrame, endFrame);

        /// <summary>
        /// Upper boundary of the range after ordering.
        /// </summary>
        public int MaxFrame => Mathf.Max(startFrame, endFrame);

        /// <summary>
        /// Returns true when <paramref name="frame"/> is inside this inclusive range.
        /// </summary>
        public bool Contains(int frame)
        {
            return frame >= MinFrame && frame <= MaxFrame;
        }

        /// <summary>
        /// Clamps and orders the range into [minAllowed, maxAllowed].
        /// After normalization, startFrame is guaranteed to be <= endFrame.
        /// </summary>
        public void Normalize(int minAllowed, int maxAllowed)
        {
            int min = Mathf.Max(1, minAllowed);
            int max = Mathf.Max(min, maxAllowed);

            startFrame = Mathf.Clamp(startFrame, min, max);
            endFrame = Mathf.Clamp(endFrame, min, max);
            if (startFrame > endFrame)
            {
                (startFrame, endFrame) = (endFrame, startFrame);
            }
        }
    }
}
