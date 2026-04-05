using Coins.Models;
using Economy;
using MVC.Bind;
using Reactivity.Fields;
using Units.Models;

namespace Coins.Binds {
    public class CoinsBind : Binder<CoinsModel> {
        protected override void Bind(CoinsModel model) {
            model.all = new ObservedList<CoinModel>();
            
            model.createCoinFromUnit = new InputListener<UnitModel, Money>();
            model.moveToTarget = new InputListener<CoinModel, IMoneyConsumer>();
        }
    }
}