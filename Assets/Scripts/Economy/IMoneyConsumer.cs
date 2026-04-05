using Reactivity.Fields;
using UnityEngine;

namespace Economy {
    public interface IMoneyConsumer {
        Observed<Money> predictedStorage { get; set; }
        Observed<Money> storage { get; set; }
        Observed<Money> targetMoney { get; set; }
        Vector3 storagePosition { get; }
        Observed<bool> isActive { get; }
    }
}