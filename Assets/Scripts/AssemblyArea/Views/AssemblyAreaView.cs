using System;
using AssemblyArea.Models;
using Buildings.Views;
using DG.Tweening;
using UnityEngine;

namespace AssemblyArea.Views {
    public class AssemblyAreaView : BuildingView<AssemblyAreaModel> {
        [field: SerializeField]
        public LevelConfig[] levels { get; private set; }
        
        [Serializable]
        public class LevelConfig {
            [field: SerializeField]
            public int playerLevel { get; private set; }
            
            [field: SerializeField]
            public Transform[] points { get; private set; }
            
            [field: SerializeField]
            public GameObject background { get; private set; }
        }
        
        public override void Construct(AssemblyAreaModel model) {
            base.Construct(model);
            
            ApplyLevel(_model.areaLevel);
            _model.areaLevel.AddListener(ApplyLevel);
        }
        
        public override void Unload() {
            base.Unload();
            
            _model.areaLevel.RemoveListener(ApplyLevel);
        }
        
        private void ApplyLevel(int level) {
            for (int levelId = 0; levelId < levels.Length; levelId++) {
                levels[levelId].background.SetActive(levelId == level);
                
                if (levelId == level) {
                    levels[levelId].background.transform.DOKill();
                    levels[levelId].background.transform.localScale = Vector3.one;
                    levels[levelId].background.transform.DOPunchScale(Vector3.one * 0.2f, 0.2f, 1, 1).SetEase(Ease.OutBounce);
                }
                
                for (int pointId = 0; pointId < levels[levelId].points.Length; pointId++) {
                    levels[levelId].points[pointId].gameObject.SetActive(levelId <= level);
                }
            }
        }
    }
}