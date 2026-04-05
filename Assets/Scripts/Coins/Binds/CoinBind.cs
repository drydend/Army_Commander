using Coins.Models;
using Coins.Views;
using Economy;
using MVC.Bind;
using Reactivity.Fields;

namespace Coins.Binds {
    public class CoinBind : Binder<CoinModel> {
        private readonly CoinView _view;
        private readonly Money _money;
        
        public CoinBind(CoinView view, Money money) {
            _view = view;
            _money = money;
        }
        
        protected override void Bind(CoinModel model) {
            model.transform = _view.transform;
            model.value = _money;
            model.state = new Observed<CoinModel.State>();
        }
    }
}