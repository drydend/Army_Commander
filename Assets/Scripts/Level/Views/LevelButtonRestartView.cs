using Level.Model;
using MVC.Contexts;
using MVC.Loop;
using UnityEngine;
using UnityEngine.UI;

namespace Level.Views {
    public class LevelButtonRestartView : View, IApplyResolving, IUnload {
        [field: SerializeField]
        public Button button { get; private set; }
        
        private LevelWinWindowModel _window;
        
        public void ApplyResolving() {
            ProjectContext.data.Get(out _window);
            button.onClick.AddListener(_window.restart.Send);
        }
        
        public void Unload() {
            button.onClick.RemoveAllListeners();
        }
    }
}