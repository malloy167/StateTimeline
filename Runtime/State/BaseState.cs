using System;
using System.Collections.Generic;
using StateTimeline.Runtime.Config;
using UnityEngine;

namespace StateTimeline.Runtime.State
{
    public abstract class BaseState
    {
        private readonly StateWindowConfig config;

        private float elapsedTime;
        private int currentFrame;
        private readonly List<bool> windowActive = new();
        private readonly List<bool> windowTailClosed = new();
        private readonly Dictionary<WindowActionType, Action<int>> enterActions = new();
        private readonly Dictionary<WindowActionType, Action<int>> exitActions = new();
        
        protected bool HasTimelineConfig => config != null;
        protected float ElapsedTimeSeconds => elapsedTime;
        protected int CurrentFrame => currentFrame;
        protected int TotalFrame => HasTimelineConfig ? Mathf.Max(1, config.totalFrame) : 1;
        protected int FrameRate => HasTimelineConfig ? Mathf.Max(1, config.frameRate) : 60;
        protected float TotalDurationSeconds => HasTimelineConfig ? ComputeTotalDurationSeconds() : 0f;
        protected bool IsNaturallyFinished => HasTimelineConfig && elapsedTime >= ComputeTotalDurationSeconds();

        protected BaseState(StateWindowConfig config = null)
        {
            this.config = config;
            int windowCount = HasTimelineConfig && this.config?.windows != null ? this.config.windows.Count : 0;
            PrepareWindowFlags(windowCount);
        }
        
        protected void Register(WindowActionType action, Action<int> onEnter, Action<int> onExit)
        {
            enterActions[action] = onEnter;
            exitActions[action] = onExit;
        }

        public virtual void Enter()
        {
            OnEnterBeforeTimeline();
            elapsedTime = 0f;
            currentFrame = 1;
            ResetWindowRuntimeState();
            if (HasTimelineConfig)
            {
                EvaluateWindows(currentFrame, currentFrame);
            }
        }
        
        public void Tick(float deltaTime)
        {
            elapsedTime += deltaTime;
            if (HasTimelineConfig)
            {
                int nextFrame = GetCurrentFrame(elapsedTime, config.frameRate, config.totalFrame);
                EvaluateWindows(currentFrame, nextFrame);
                currentFrame = nextFrame;
            }
            
            OnTickAfterTimeline(deltaTime);
        }

        public void Exit()
        {
            OnExit();
        }

        private void PrepareWindowFlags(int count)
        {
            windowActive.Clear();
            windowTailClosed.Clear();
            for (int i = 0; i < count; i++) windowActive.Add(false);
            for (int i = 0; i < count; i++) windowTailClosed.Add(false);
        }

        private void ResetWindowRuntimeState()
        {
            if (!HasTimelineConfig || config.windows == null)
            {
                windowActive.Clear();
                windowTailClosed.Clear();
                return;
            }

            if (windowActive.Count != config.windows.Count || windowTailClosed.Count != config.windows.Count)
            {
                PrepareWindowFlags(config.windows.Count);
                return;
            }

            for (int i = 0; i < windowActive.Count; i++) windowActive[i] = false;
            for (int i = 0; i < windowTailClosed.Count; i++) windowTailClosed[i] = false;
        }

        private void EvaluateWindows(int fromFrame, int toFrame)
        {
            if (!HasTimelineConfig || config.windows == null) return;
            if (windowActive.Count != config.windows.Count)
            {
                PrepareWindowFlags(config.windows.Count);
            }

            for (int i = 0; i < config.windows.Count; i++)
            {
                ActionFrameWindow window = config.windows[i];
                if (!window.enabled || window.actionType == WindowActionType.None) continue;
                if (fromFrame == toFrame && toFrame == config.totalFrame && windowTailClosed[i]) continue;

                bool active = windowActive[i];
                ProcessWindow(fromFrame, toFrame, window.range, ref active, window.actionType);

                if (active && toFrame == config.totalFrame && !windowTailClosed[i])
                {
                    active = false;
                    windowTailClosed[i] = true;
                    Dispatch(exitActions, window.actionType, config.totalFrame);
                }

                windowActive[i] = active;
            }
        }

        private void ProcessWindow(int fromFrame, int toFrame, FrameRange range, ref bool active, WindowActionType actionType)
        {
            int min = Mathf.Min(fromFrame, toFrame);
            int max = Mathf.Max(fromFrame, toFrame);

            for (int f = min; f <= max; f++)
            {
                bool inside = range.Contains(f);
                if (!active && inside)
                {
                    active = true;
                    Dispatch(enterActions, actionType, f);
                }
                else if (active && !inside)
                {
                    active = false;
                    int exitFrame = Mathf.Max(1, f - 1);
                    Dispatch(exitActions, actionType, exitFrame);
                }
            }
        }
        
        private static void Dispatch(
            Dictionary<WindowActionType, Action<int>> actions,
            WindowActionType actionType,
            int frame)
        {
            if (actions.TryGetValue(actionType, out Action<int> action))
            {
                action?.Invoke(frame);
            }
            else
            {
                Debug.LogWarning($"no action for actionType {actionType}");
            }
        }

        private static int GetCurrentFrame(float elapsedSeconds, int frameRate, int totalFrame)
        {
            if (frameRate <= 0 || totalFrame <= 0) return 1;
            int frame = 1 + (int)Mathf.Floor(elapsedSeconds * frameRate);
            if (frame < 1) frame = 1;
            if (frame > totalFrame) frame = totalFrame;
            return frame;
        }

        private float ComputeTotalDurationSeconds()
        {
            if (config.frameRate <= 0) return 0f;
            return (float)config.totalFrame / config.frameRate;
        }

        protected abstract void OnEnterBeforeTimeline();
        protected abstract void OnTickAfterTimeline(float deltaTime);
        protected abstract void OnExit();
    }
}
