using System.Collections.Generic;
using StateTimeline.Runtime.Config;
using UnityEditor;
using UnityEngine;

namespace StateTimeline.Samples.Basic.Editor
{
    public static class SampleConfigFactory
    {
        [MenuItem("Assets/StateTimeline/Samples/Create Basic Window Configs")]
        public static void CreateBasicWindowConfigs()
        {
            string folder = GetSelectedFolderOrDefault();
            if (string.IsNullOrEmpty(folder))
            {
                Debug.LogError("No valid folder selected for creating sample configs.");
                return;
            }

            StateWindowConfig attack = CreateConfigAsset(folder, "Sample_AttackConfig");
            SetClipAndSync(attack, FindClip("Attack"));
            attack.windows = new List<ActionFrameWindow>
            {
                new ActionFrameWindow
                {
                    enabled = true,
                    name = "Hitbox",
                    actionType = WindowActionType.AttackHitbox,
                    range = MakeRange(6, 14)
                }
            };
            EditorUtility.SetDirty(attack);

            StateWindowConfig dodge = CreateConfigAsset(folder, "Sample_DodgeConfig");
            SetClipAndSync(dodge, FindClip("Dodge"));
            dodge.windows = new List<ActionFrameWindow>
            {
                new ActionFrameWindow
                {
                    enabled = true,
                    name = "Invincible",
                    actionType = WindowActionType.DodgeInvincible,
                    range = MakeRange(3, 10)
                },
                new ActionFrameWindow
                {
                    enabled = true,
                    name = "Cancelable",
                    actionType = WindowActionType.DodgeCancelable,
                    range = MakeRange(20, 39)
                }
            };
            EditorUtility.SetDirty(dodge);

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Selection.activeObject = dodge;
            Debug.Log("Sample configs created in: " + folder);
        }

        private static StateWindowConfig CreateConfigAsset(string folder, string fileName)
        {
            StateWindowConfig cfg = ScriptableObject.CreateInstance<StateWindowConfig>();
            cfg.totalFrame = 30;
            cfg.frameRate = 30;

            string path = AssetDatabase.GenerateUniqueAssetPath($"{folder}/{fileName}.asset");
            AssetDatabase.CreateAsset(cfg, path);
            return cfg;
        }

        private static void SetClipAndSync(StateWindowConfig config, AnimationClip clip)
        {
            SerializedObject so = new SerializedObject(config);
            so.FindProperty("clip").objectReferenceValue = clip;
            so.FindProperty("autoSyncFromClip").boolValue = true;
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        private static AnimationClip FindClip(string clipName)
        {
            string[] guids = AssetDatabase.FindAssets($"t:AnimationClip {clipName}");
            foreach (string guid in guids)
            {
                string path = AssetDatabase.GUIDToAssetPath(guid);
                AnimationClip clip = AssetDatabase.LoadAssetAtPath<AnimationClip>(path);
                if (clip != null && clip.name == clipName)
                {
                    return clip;
                }
            }

            return null;
        }

        private static string GetSelectedFolderOrDefault()
        {
            Object selected = Selection.activeObject;
            if (selected == null)
            {
                return "Assets";
            }

            string path = AssetDatabase.GetAssetPath(selected);
            if (string.IsNullOrEmpty(path))
            {
                return "Assets";
            }

            if (AssetDatabase.IsValidFolder(path))
            {
                return path;
            }

            string folder = System.IO.Path.GetDirectoryName(path);
            return string.IsNullOrEmpty(folder) ? "Assets" : folder.Replace("\\", "/");
        }

        private static FrameRange MakeRange(int start, int end)
        {
            FrameRange range = default;
            SerializedObject wrapper = new SerializedObject(ScriptableObject.CreateInstance<FrameRangeWrapper>());
            SerializedProperty prop = wrapper.FindProperty("value");
            prop.FindPropertyRelative("startFrame").intValue = start;
            prop.FindPropertyRelative("endFrame").intValue = end;
            wrapper.ApplyModifiedPropertiesWithoutUndo();
            range = ((FrameRangeWrapper)wrapper.targetObject).value;
            Object.DestroyImmediate(wrapper.targetObject);
            return range;
        }

        private sealed class FrameRangeWrapper : ScriptableObject
        {
            public FrameRange value;
        }
    }
}
