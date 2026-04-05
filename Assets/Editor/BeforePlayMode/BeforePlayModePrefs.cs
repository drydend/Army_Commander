using System.IO;
using UnityEditor;
using UnityEngine;

namespace ProjectEditor.BeforePlayMode {
    public sealed class BeforePlayModePrefs {
        private static string _project = Path.GetFileName(Path.GetDirectoryName(Application.dataPath));
        
        private const string _ENABLE = "BeforePlayMode_IsEnable";
        private const string _BOOT_SCENE_ID = "BeforePlayMode_DefaultBootSceneId";
        
        public void SaveEnable(bool value) {
            EditorPrefs.SetBool($"{_project}_{_ENABLE}", value);
        }
        
        public void SaveBootSceneID(int id) {
            EditorPrefs.SetInt($"{_project}_{_BOOT_SCENE_ID}", id);
        }
        
        public bool LoadEnable() {
            return EditorPrefs.GetBool($"{_project}_{_ENABLE}", true);
        }
        
        public int LoadBootSceneId() {
            return EditorPrefs.GetInt($"{_project}_{_BOOT_SCENE_ID}", 0);
        }
    }
}