using System.Collections.Generic;
using AssemblyArea.Views;
using Buildings.Models;
using Reactivity.Fields;
using UnityEngine;

namespace AssemblyArea.Models {
    public class AssemblyAreaModel : BuildingModel {
        public AssemblyAreaView.LevelConfig[] levels;
        
        public List<Transform> emptySpawnPoints;
        
        public Observed<int> areaLevel;
    }
}