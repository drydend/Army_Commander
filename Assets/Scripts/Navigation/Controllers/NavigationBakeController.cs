using System.Collections.Generic;
using Level.Views;
using MVC.Contexts;
using MVC.Controllers;
using MVC.Loop;
using UnityEngine;
using UnityEngine.AI;

namespace Navigation.Controllers {
    public class NavigationBakeController : IController, IBeginPlay {
        private readonly LevelView _levelRoot;
        
        public NavigationBakeController() {
            ProjectContext.data.Get(out _levelRoot);
        }
        
        public void BeginPlay() => Bake();
        
        private void Bake() {
            int sourcesMask = LayerMask.GetMask("Floor", "Default");
            
            List<NavMeshBuildMarkup> markups = new List<NavMeshBuildMarkup>();
            List<NavMeshBuildSource> sources = new List<NavMeshBuildSource>();
            
            NavMeshBuilder.CollectSources(_levelRoot.transform, sourcesMask, NavMeshCollectGeometry.PhysicsColliders, 0, markups, sources);
            
            NavMeshBuildSettings[] settings = new NavMeshBuildSettings[NavMesh.GetSettingsCount()];
            
            for (int i = 0; i < settings.Length; i++) {
                settings[i] = NavMesh.GetSettingsByIndex(i);
            }
            
            for (int i = 0; i < settings.Length; i++) {
                NavMeshData data = NavMeshBuilder.BuildNavMeshData(settings[i], sources, new Bounds(Vector3.zero, Vector3.one * 10000), Vector3.zero, Quaternion.identity);
                NavMesh.AddNavMeshData(data);
            }
        }
    }
}