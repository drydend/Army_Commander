using System;
using UnityEngine;

namespace Economy {
    [Serializable]
    public class MoneyLink {
        [field: SerializeField]
        public int gold { get; private set; }
        
        [field: SerializeField]
        public int silver { get; private set; }
        
        public static implicit operator Money(MoneyLink link) => new Money(link.GetMoneyType(), link.gold, link.silver);
        
        private MoneyType GetMoneyType() {
            MoneyType type = MoneyType.None;
            
            if (gold > 0) {
                type |= MoneyType.Gold;
            }
            
            if (silver > 0) {
                type |= MoneyType.Silver;
            }
            
            return type;
        }
    }
}