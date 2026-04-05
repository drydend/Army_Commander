using Buildings.Models;
using UnityEngine;

namespace AssemblyArea.Models {
    public static class AssemblyModeExtensions {
        public static bool IsHaveEmptySpawnPoint(this BuildingsModel buildings) {
            for (int areaId = 0; areaId < buildings.assemblyAreas.Count; areaId++) {
                if (buildings.assemblyAreas[areaId].state.value == BuildingModel.State.Active) {
                    if (buildings.assemblyAreas[areaId].emptySpawnPoints.Count > 0) {
                        return true;
                    }
                }
            }
            
            return false;
        }
        
        public static bool TryGetEmptySpawnPoint(this BuildingsModel buildings, out Transform spawnPoint) {
            for (int areaId = 0; areaId < buildings.assemblyAreas.Count; areaId++) {
                if (buildings.assemblyAreas[areaId].state.value == BuildingModel.State.Active) {
                    if (buildings.assemblyAreas[areaId].TryGetEmptySpawnPoint(out spawnPoint)) {
                        return true;
                    }
                }
            }
            
            spawnPoint = null;
            return false;
        }
        
        public static bool TryGetEmptySpawnPoint(this AssemblyAreaModel model, out Transform spawnPoint) {
            if (model.emptySpawnPoints.Count > 0) {
                spawnPoint = model.emptySpawnPoints[0];
                model.emptySpawnPoints.RemoveAt(0);
                return true;
            }
            
            spawnPoint = null;
            return false;
        }
    }
}