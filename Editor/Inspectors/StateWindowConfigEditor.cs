using StateTimeline.Runtime.Config;
using UnityEditor;
using UnityEngine;

namespace StateTimeline.Editor
{
    [CustomEditor(typeof(StateWindowConfig))]
    public class StateWindowConfigEditor : UnityEditor.Editor
    {
        internal static bool DrawInStandaloneWindow;

        private const float LeftLabelWidth = 170f;
        private const float RowHeight = 22f;
        private const float HeaderHeight = 26f;
        private const float VerticalPadding = 8f;

        private SerializedProperty clipProperty;
        private SerializedProperty autoSyncFromClipProperty;
        private SerializedProperty totalFrameProperty;
        private SerializedProperty frameRateProperty;
        private SerializedProperty windowsProperty;

        private static readonly Color BackgroundColor = new Color(0.14f, 0.14f, 0.14f, 1f);
        private static readonly Color HeaderColor = new Color(0.20f, 0.20f, 0.20f, 1f);
        private static readonly Color GridColor = new Color(1f, 1f, 1f, 0.08f);
        private static readonly Color TrackColor = new Color(1f, 1f, 1f, 0.05f);
        private static readonly Color DisabledTrackColor = new Color(1f, 1f, 1f, 0.03f);
        private static readonly Color HandleColor = new Color(1f, 1f, 1f, 0.32f);

        private enum DragMode
        {
            None,
            Move,
            ResizeStart,
            ResizeEnd
        }

        private DragMode dragMode = DragMode.None;
        private int dragWindowIndex = -1;
        private int dragOriginStart = 1;
        private int dragOriginEnd = 1;
        private int dragStartMouseFrame = 1;

        private void OnEnable()
        {
            clipProperty = serializedObject.FindProperty("clip");
            autoSyncFromClipProperty = serializedObject.FindProperty("autoSyncFromClip");
            totalFrameProperty = serializedObject.FindProperty("totalFrame");
            frameRateProperty = serializedObject.FindProperty("frameRate");
            windowsProperty = serializedObject.FindProperty("windows");
        }

        public override void OnInspectorGUI()
        {
            serializedObject.Update();

            EditorGUILayout.PropertyField(clipProperty);
            EditorGUILayout.PropertyField(autoSyncFromClipProperty);
            EditorGUILayout.PropertyField(totalFrameProperty);
            EditorGUILayout.PropertyField(frameRateProperty);

            int totalFrames = Mathf.Max(1, totalFrameProperty.intValue);
            int frameRate = Mathf.Max(1, frameRateProperty.intValue);
            float duration = (float)totalFrames / frameRate;
            EditorGUILayout.HelpBox(
                "Timeline Range: 1 - " + totalFrames +
                "    Duration: " + duration.ToString("0.###") + "s @ " + frameRate + "fps",
                MessageType.None);

            if (!DrawInStandaloneWindow)
            {
                if (GUILayout.Button("Open Timeline Window"))
                {
                    StateWindowTimelineWindow.Open(target as StateWindowConfig);
                }
            }
            else
            {
                EditorGUILayout.HelpBox("You are already editing this config in the standalone timeline window.", MessageType.Info);
            }

            EditorGUILayout.Space(6f);
            EditorGUILayout.PropertyField(windowsProperty, true);
            SanitizeWindowRanges(totalFrames);

            EditorGUILayout.Space(8f);
            DrawTimelinePreview();

            serializedObject.ApplyModifiedProperties();
        }

        private void DrawTimelinePreview()
        {
            int totalFrames = Mathf.Max(1, totalFrameProperty.intValue);
            int rowCount = windowsProperty != null ? Mathf.Max(1, windowsProperty.arraySize) : 1;
            float height = HeaderHeight + rowCount * RowHeight + VerticalPadding * 2f;

            Rect rect = GUILayoutUtility.GetRect(0f, height, GUILayout.ExpandWidth(true));
            EditorGUI.DrawRect(rect, BackgroundColor);

            Rect headerRect = new Rect(rect.x, rect.y, rect.width, HeaderHeight);
            EditorGUI.DrawRect(headerRect, HeaderColor);

            Rect timelineRect = new Rect(
                rect.x + LeftLabelWidth,
                rect.y + HeaderHeight,
                rect.width - LeftLabelWidth - 8f,
                rect.height - HeaderHeight - VerticalPadding);

            GUIStyle titleStyle = new GUIStyle(EditorStyles.boldLabel)
            {
                normal = { textColor = Color.white },
                fontSize = 11
            };
            GUI.Label(new Rect(rect.x + 8f, rect.y + 4f, 220f, 18f), "Window Timeline (Preview)", titleStyle);

            DrawRuler(headerRect, timelineRect, totalFrames);

            if (windowsProperty == null || windowsProperty.arraySize == 0)
            {
                GUI.Label(
                    new Rect(rect.x + 8f, rect.y + HeaderHeight + 4f, rect.width - 16f, 18f),
                    "No windows configured.",
                    EditorStyles.miniLabel);
                return;
            }

            for (int i = 0; i < windowsProperty.arraySize; i++)
            {
                SerializedProperty windowProperty = windowsProperty.GetArrayElementAtIndex(i);
                DrawWindowRow(rect, timelineRect, totalFrames, i, windowProperty);
            }
        }

        private void DrawRuler(Rect headerRect, Rect timelineRect, int totalFrames)
        {
            GUIStyle miniStyle = new GUIStyle(EditorStyles.miniLabel)
            {
                normal = { textColor = new Color(1f, 1f, 1f, 0.75f) },
                alignment = TextAnchor.UpperLeft
            };

            int majorStep = GetMajorTickStep(totalFrames);
            float minLabelGapPx = 24f;
            float pxPerFrame = timelineRect.width / Mathf.Max(1f, totalFrames);
            int minStepByWidth = Mathf.Max(1, Mathf.CeilToInt(minLabelGapPx / Mathf.Max(0.0001f, pxPerFrame)));
            int step = Mathf.Max(majorStep, minStepByWidth);

            float labelY = headerRect.y + 5f;
            Rect lastLabelRect = new Rect(float.NegativeInfinity, labelY, 0f, 16f);

            for (int frame = 1; frame <= totalFrames; frame++)
            {
                float t = (frame - 1f) / Mathf.Max(1f, totalFrames);
                float x = Mathf.Lerp(timelineRect.xMin, timelineRect.xMax, t);
                bool isMajor = frame == 1 || (frame % step) == 0;
                float tickHeight = isMajor ? 10f : 5f;
                Color tickColor = isMajor ? new Color(1f, 1f, 1f, 0.20f) : new Color(1f, 1f, 1f, 0.10f);

                Rect tick = new Rect(x, headerRect.yMax - tickHeight, 1f, tickHeight);
                EditorGUI.DrawRect(tick, tickColor);

                if (isMajor)
                {
                    Rect grid = new Rect(x, headerRect.yMax, 1f, headerRect.height + (windowsProperty.arraySize * RowHeight));
                    EditorGUI.DrawRect(grid, GridColor);
                }
            }

            for (int frame = 1; frame <= totalFrames; frame++)
            {
                if (!(frame == 1 || (frame % step) == 0)) continue;

                float t = (frame - 1f) / Mathf.Max(1f, totalFrames);
                float x = Mathf.Lerp(timelineRect.xMin, timelineRect.xMax, t);
                string labelText = frame.ToString();
                float labelWidth = miniStyle.CalcSize(new GUIContent(labelText)).x + 6f;
                Rect labelRect = new Rect(x + 2f, labelY, labelWidth, 16f);

                bool overlapPrev = labelRect.xMin < lastLabelRect.xMax + minLabelGapPx;
                if (overlapPrev) continue;
                GUI.Label(labelRect, labelText, miniStyle);
                lastLabelRect = labelRect;
            }

            EditorGUI.DrawRect(
                new Rect(
                    timelineRect.xMax,
                    headerRect.yMax - 10f,
                    1f,
                    headerRect.height + (windowsProperty.arraySize * RowHeight) + 10f),
                new Color(1f, 1f, 1f, 0.28f));
        }

        private void SanitizeWindowRanges(int totalFrames)
        {
            if (windowsProperty == null) return;

            int maxFrame = Mathf.Max(1, totalFrames);
            for (int i = 0; i < windowsProperty.arraySize; i++)
            {
                SerializedProperty windowProperty = windowsProperty.GetArrayElementAtIndex(i);
                SerializedProperty rangeProperty = windowProperty.FindPropertyRelative("range");
                if (rangeProperty == null) continue;

                SerializedProperty startProperty = rangeProperty.FindPropertyRelative("startFrame");
                SerializedProperty endProperty = rangeProperty.FindPropertyRelative("endFrame");
                if (startProperty == null || endProperty == null) continue;

                int start = Mathf.Clamp(startProperty.intValue, 1, maxFrame);
                int end = Mathf.Clamp(endProperty.intValue, 1, maxFrame);
                if (start > end)
                {
                    (start, end) = (end, start);
                }

                startProperty.intValue = start;
                endProperty.intValue = end;
            }
        }

        private void DrawWindowRow(Rect fullRect, Rect timelineRect, int totalFrames, int index, SerializedProperty windowProperty)
        {
            float y = fullRect.y + HeaderHeight + index * RowHeight + 1f;
            Rect labelRect = new Rect(fullRect.x + 8f, y + 2f, LeftLabelWidth - 12f, RowHeight - 4f);
            Rect trackRect = new Rect(timelineRect.x, y, timelineRect.width, RowHeight - 2f);

            SerializedProperty enabledProperty = windowProperty.FindPropertyRelative("enabled");
            SerializedProperty nameProperty = windowProperty.FindPropertyRelative("name");
            SerializedProperty actionProperty = windowProperty.FindPropertyRelative("actionType");
            if (actionProperty == null)
            {
                actionProperty = windowProperty.FindPropertyRelative("action");
            }

            SerializedProperty rangeProperty = windowProperty.FindPropertyRelative("range");
            SerializedProperty startProperty = rangeProperty.FindPropertyRelative("startFrame");
            SerializedProperty endProperty = rangeProperty.FindPropertyRelative("endFrame");

            bool enabled = enabledProperty != null && enabledProperty.boolValue;
            string displayName = nameProperty != null && !string.IsNullOrEmpty(nameProperty.stringValue)
                ? nameProperty.stringValue
                : "Window " + (index + 1);

            EditorGUI.DrawRect(trackRect, enabled ? TrackColor : DisabledTrackColor);

            GUIStyle labelStyle = new GUIStyle(EditorStyles.miniLabel)
            {
                normal = { textColor = enabled ? Color.white : new Color(1f, 1f, 1f, 0.45f) },
                clipping = TextClipping.Clip
            };
            GUI.Label(labelRect, displayName, labelStyle);

            if (!enabled || actionProperty == null || actionProperty.enumValueIndex == 0)
            {
                return;
            }

            int start = startProperty != null ? startProperty.intValue : 1;
            int end = endProperty != null ? endProperty.intValue : 1;
            DrawWindowBar(
                trackRect,
                actionProperty.enumValueIndex,
                start,
                end,
                totalFrames,
                actionProperty,
                index,
                displayName,
                startProperty,
                endProperty);
        }

        private void DrawWindowBar(
            Rect trackRect,
            int actionIndex,
            int startFrame,
            int endFrame,
            int totalFrames,
            SerializedProperty actionProperty,
            int windowIndex,
            string displayName,
            SerializedProperty startProperty,
            SerializedProperty endProperty)
        {
            int clampedStart = Mathf.Clamp(startFrame, 1, totalFrames);
            int clampedEnd = Mathf.Clamp(endFrame, 1, totalFrames);
            if (clampedStart > clampedEnd) (clampedStart, clampedEnd) = (clampedEnd, clampedStart);

            float startT = (clampedStart - 1f) / Mathf.Max(1f, totalFrames);
            float endT = clampedEnd / Mathf.Max(1f, totalFrames);

            float xMin = Mathf.Lerp(trackRect.xMin, trackRect.xMax, startT);
            float xMax = Mathf.Lerp(trackRect.xMin, trackRect.xMax, endT);
            if (xMax <= xMin) xMax = xMin + 2f;

            Rect barRect = new Rect(xMin, trackRect.y + 2f, Mathf.Max(2f, xMax - xMin), trackRect.height - 4f);
            Color barColor = GetActionColor(actionIndex);
            EditorGUI.DrawRect(barRect, barColor);

            float oneFrameWidth = Mathf.Max(1f, trackRect.width / Mathf.Max(1f, totalFrames));
            float handleWidth = Mathf.Min(oneFrameWidth, barRect.width * 0.5f);
            Rect leftHandleRect = new Rect(barRect.xMin, barRect.y, handleWidth, barRect.height);
            Rect rightHandleRect = new Rect(barRect.xMax - handleWidth, barRect.y, handleWidth, barRect.height);
            EditorGUI.DrawRect(leftHandleRect, HandleColor);
            EditorGUI.DrawRect(rightHandleRect, HandleColor);

            HandleWindowDrag(trackRect, barRect, leftHandleRect, rightHandleRect, totalFrames, windowIndex, startProperty, endProperty);

            EditorGUIUtility.AddCursorRect(leftHandleRect, MouseCursor.ResizeHorizontal);
            EditorGUIUtility.AddCursorRect(rightHandleRect, MouseCursor.ResizeHorizontal);
            EditorGUIUtility.AddCursorRect(barRect, MouseCursor.SlideArrow);

            string actionName = actionProperty.enumDisplayNames[actionProperty.enumValueIndex];
            string title = !string.IsNullOrEmpty(displayName) && !displayName.StartsWith("Window ")
                ? displayName
                : actionName;
            GUIStyle barTextStyle = new GUIStyle(EditorStyles.miniLabel)
            {
                normal = { textColor = Color.white },
                alignment = TextAnchor.MiddleCenter
            };
            GUI.Label(barRect, title + " [" + clampedStart + "-" + clampedEnd + "]", barTextStyle);
        }

        private void HandleWindowDrag(
            Rect trackRect,
            Rect barRect,
            Rect leftHandleRect,
            Rect rightHandleRect,
            int totalFrames,
            int windowIndex,
            SerializedProperty startProperty,
            SerializedProperty endProperty)
        {
            Event evt = Event.current;
            Vector2 mouse = evt.mousePosition;

            if (evt.type == EventType.MouseDown && evt.button == 0)
            {
                if (!barRect.Contains(mouse)) return;

                dragWindowIndex = windowIndex;
                dragOriginStart = startProperty.intValue;
                dragOriginEnd = endProperty.intValue;
                dragStartMouseFrame = PixelToFrame(trackRect, mouse.x, totalFrames);

                if (leftHandleRect.Contains(mouse))
                {
                    dragMode = DragMode.ResizeStart;
                }
                else if (rightHandleRect.Contains(mouse))
                {
                    dragMode = DragMode.ResizeEnd;
                }
                else
                {
                    dragMode = DragMode.Move;
                }

                evt.Use();
                return;
            }

            if (dragWindowIndex != windowIndex || dragMode == DragMode.None) return;

            if (evt.type == EventType.MouseDrag && evt.button == 0)
            {
                int currentFrame = PixelToFrame(trackRect, mouse.x, totalFrames);
                int newStart = dragOriginStart;
                int newEnd = dragOriginEnd;

                switch (dragMode)
                {
                    case DragMode.ResizeStart:
                        newStart = Mathf.Clamp(currentFrame, 1, dragOriginEnd);
                        break;
                    case DragMode.ResizeEnd:
                        newEnd = Mathf.Clamp(currentFrame, dragOriginStart, totalFrames);
                        break;
                    case DragMode.Move:
                        int delta = currentFrame - dragStartMouseFrame;
                        newStart = dragOriginStart + delta;
                        newEnd = dragOriginEnd + delta;

                        if (newStart < 1)
                        {
                            int offset = 1 - newStart;
                            newStart += offset;
                            newEnd += offset;
                        }

                        if (newEnd > totalFrames)
                        {
                            int offset = newEnd - totalFrames;
                            newStart -= offset;
                            newEnd -= offset;
                        }
                        break;
                }

                newStart = Mathf.Clamp(newStart, 1, totalFrames);
                newEnd = Mathf.Clamp(newEnd, 1, totalFrames);
                if (newStart > newEnd) (newStart, newEnd) = (newEnd, newStart);

                startProperty.intValue = newStart;
                endProperty.intValue = newEnd;

                serializedObject.ApplyModifiedProperties();
                serializedObject.Update();
                Repaint();
                evt.Use();
                return;
            }

            if (evt.type == EventType.MouseUp && evt.button == 0)
            {
                dragMode = DragMode.None;
                dragWindowIndex = -1;
                evt.Use();
            }
        }

        private static int PixelToFrame(Rect trackRect, float x, int totalFrames)
        {
            if (totalFrames <= 1) return 1;
            float t = Mathf.Clamp01((x - trackRect.xMin) / Mathf.Max(1f, trackRect.width));
            return Mathf.Clamp(Mathf.RoundToInt(Mathf.Lerp(1f, totalFrames, t)), 1, totalFrames);
        }

        private static int GetMajorTickStep(int totalFrames)
        {
            if (totalFrames <= 30) return 10;
            if (totalFrames <= 60) return 10;
            if (totalFrames <= 120) return 20;
            return 30;
        }

        private static Color GetActionColor(int actionIndex)
        {
            switch (actionIndex)
            {
                case 1: return new Color(0.90f, 0.33f, 0.25f, 0.95f);
                case 2: return new Color(0.29f, 0.60f, 0.96f, 0.95f);
                case 3: return new Color(0.21f, 0.76f, 0.45f, 0.95f);
                case 4: return new Color(0.67f, 0.41f, 0.92f, 0.95f);
                default: return new Color(0.70f, 0.70f, 0.70f, 0.90f);
            }
        }
    }
}
