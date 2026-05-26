using System.Collections.Generic;
using UnityEngine;

namespace StateTimeline.Runtime.Config
{
    /// <summary>
    /// Asset that stores timeline window data for a single state.
    /// Runtime states read this config to evaluate frame windows.
    /// </summary>
    [CreateAssetMenu(fileName = "StateWindowConfig", menuName = "CustomConfig/StateWindow")]
    public class StateWindowConfig : ScriptableObject
    {
        [SerializeField] private AnimationClip clip;
        [SerializeField] private bool autoSyncFromClip = true;
        
        /// <summary>
        /// Total frame count of this state timeline.
        /// </summary>
        [Min(1)] public int totalFrame = 30;

        /// <summary>
        /// Timeline frame rate used by runtime frame conversion.
        /// </summary>
        [Min(1)] public int frameRate = 30;

        /// <summary>
        /// List of configured action windows on this timeline.
        /// </summary>
        public List<ActionFrameWindow> windows = new();
        
        /// <summary>
        /// Optional animation clip reference used for auto-sync.
        /// </summary>
        public AnimationClip Clip => clip;

        /// <summary>
        /// When true, totalFrame/frameRate are synchronized from clip.
        /// </summary>
        public bool AutoSyncFromClip => autoSyncFromClip;

        /// <summary>
        /// Editor-time validation hook.
        /// Synchronizes from clip and normalizes all window ranges.
        /// </summary>
        private void OnValidate()
        {
            SyncFromClip();
            NormalizeWindows();
        }

        /// <summary>
        /// Updates frameRate and totalFrame from the assigned clip.
        /// </summary>
        private void SyncFromClip()
        {
            if (!autoSyncFromClip || clip == null) return;

            int clipFrameRate = Mathf.RoundToInt(clip.frameRate);
            if (clipFrameRate > 0) frameRate = clipFrameRate;

            float frames = clip.length * frameRate;
            totalFrame = Mathf.Max(1, Mathf.RoundToInt(frames));
        }

        /// <summary>
        /// Clamps global values and normalizes every window range to [1, totalFrame].
        /// </summary>
        private void NormalizeWindows()
        {
            totalFrame = Mathf.Max(1, totalFrame);
            frameRate = Mathf.Max(1, frameRate);
            if (windows == null) return;

            for (int i = 0; i < windows.Count; i++)
            {
                var item = windows[i];
                item.range.Normalize(1, totalFrame);
                windows[i] = item;
            }
        }
    }
}
