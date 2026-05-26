using StateTimeline.Runtime.Config;
using UnityEditor;
using UnityEngine;

namespace StateTimeline.Editor
{
    public class StateWindowTimelineWindow : EditorWindow
    {
        private StateWindowConfig targetConfig;
        private UnityEditor.Editor cachedEditor;
        private Vector2 scroll;

        [MenuItem("Window/StateTimeline/State Window Timeline")]
        public static void OpenWindow()
        {
            GetWindow<StateWindowTimelineWindow>("State Timeline");
        }

        public static void Open(StateWindowConfig config)
        {
            StateWindowTimelineWindow window = GetWindow<StateWindowTimelineWindow>("State Timeline");
            window.SetTarget(config);
            window.Show();
            window.Focus();
        }

        [MenuItem("Assets/StateTimeline/Open State Window Timeline", true)]
        private static bool ValidateOpenFromAsset()
        {
            return Selection.activeObject is StateWindowConfig;
        }

        [MenuItem("Assets/StateTimeline/Open State Window Timeline")]
        private static void OpenFromAsset()
        {
            Open(Selection.activeObject as StateWindowConfig);
        }

        private void OnEnable()
        {
            minSize = new Vector2(520f, 320f);
        }

        private void OnDisable()
        {
            if (cachedEditor != null)
            {
                DestroyImmediate(cachedEditor);
                cachedEditor = null;
            }
        }

        private void OnSelectionChange()
        {
            if (Selection.activeObject is StateWindowConfig cfg && targetConfig == null)
            {
                SetTarget(cfg);
                Repaint();
            }
        }

        private void OnGUI()
        {
            DrawToolbar();
            EditorGUILayout.Space(4f);

            if (targetConfig == null)
            {
                EditorGUILayout.HelpBox("Select a StateWindowConfig asset to edit timeline.", MessageType.Info);
                return;
            }

            UnityEditor.Editor.CreateCachedEditor(targetConfig, null, ref cachedEditor);
            if (cachedEditor == null)
            {
                EditorGUILayout.HelpBox("Failed to create editor for selected config.", MessageType.Warning);
                return;
            }

            scroll = EditorGUILayout.BeginScrollView(scroll);
            StateWindowConfigEditor.DrawInStandaloneWindow = true;
            try
            {
                cachedEditor.OnInspectorGUI();
            }
            finally
            {
                StateWindowConfigEditor.DrawInStandaloneWindow = false;
            }

            EditorGUILayout.EndScrollView();
        }

        private void DrawToolbar()
        {
            EditorGUILayout.BeginHorizontal(EditorStyles.toolbar);

            StateWindowConfig newTarget = EditorGUILayout.ObjectField(
                targetConfig,
                typeof(StateWindowConfig),
                false,
                GUILayout.MinWidth(220f)) as StateWindowConfig;

            if (newTarget != targetConfig)
            {
                SetTarget(newTarget);
            }

            GUILayout.FlexibleSpace();

            if (GUILayout.Button("Use Selection", EditorStyles.toolbarButton))
            {
                SetTarget(Selection.activeObject as StateWindowConfig);
            }

            EditorGUILayout.EndHorizontal();
        }

        private void SetTarget(StateWindowConfig config)
        {
            if (targetConfig == config) return;

            targetConfig = config;

            if (cachedEditor != null)
            {
                DestroyImmediate(cachedEditor);
                cachedEditor = null;
            }

            if (targetConfig != null)
            {
                titleContent = new GUIContent("State Timeline");
            }
        }
    }
}
