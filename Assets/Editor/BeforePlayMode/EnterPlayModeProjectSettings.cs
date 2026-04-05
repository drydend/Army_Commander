using System.Collections.Generic;
using UnityEditor;

namespace ProjectEditor.BeforePlayMode {
    [InitializeOnLoad]
    public static class EnterPlayModeProjectSettings {
        private static readonly BootSceneModule _bootScene;
        
        static EnterPlayModeProjectSettings() {
            _bootScene = new BootSceneModule();
            
            LoadStartState();
        }
        
        [SettingsProvider]
        public static SettingsProvider CreateMyCustomSettingsProvider() {
            SettingsProvider provider = new SettingsProvider("Project/Editor/Before Play Mode", SettingsScope.Project);
            
            provider.label = "Before Play Mode";
            provider.guiHandler = OnDrawSettings;
            provider.keywords = new HashSet<string>(new[] { "Async", "DoTween" });
            
            LoadStartState();
            
            return provider;
        }
        
        private static void LoadStartState() {
            _bootScene.Init();
        }
        
        private static void OnDrawSettings(string obj) {
            _bootScene.Draw();
        }
    }
}