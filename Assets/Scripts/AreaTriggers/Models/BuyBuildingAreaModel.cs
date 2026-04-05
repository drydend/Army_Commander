using Buildings.Models;
using Economy;
using MVC;
using Reactivity.Fields;
using UnityEngine;

namespace AreaTriggers.Models {
    public class BuyBuildingAreaModel  : IMoneyConsumer, IDependency, IAreaTrigger {
        public Money price;
        public BuildingModel building;
        public Vector3 storagePosition => coinTarget.position;
        
        public Transform coinTarget;
        public Observed<bool> isActive { get; set; }
        public Observed<Money> predictedStorage { get; set; }
        public Observed<Money> storage { get; set; }
        public Observed<Money> targetMoney { get; set; }
        
        public InputListener onPlayerEnter { get; set; }
        public InputListener onPlayerExit { get; set; }
    }
}