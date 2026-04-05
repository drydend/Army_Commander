using Economy;
using MVC;
using Reactivity.Fields;
using Units.Models;

namespace Coins.Models {
    public class CoinsModel : IDependency {
        public ObservedList<CoinModel> all;
        
        public InputListener<UnitModel, Money> createCoinFromUnit;
        public InputListener<CoinModel, IMoneyConsumer> moveToTarget;
    }
}