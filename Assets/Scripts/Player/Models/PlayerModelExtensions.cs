using Coins.Models;
using Economy;
using UnityEngine;

namespace Player.Models {
    public static class PlayerModelExtensions {
        public static  bool TryGetCoinOfType(this PlayerModel model, MoneyType type, out CoinModel coin) {
            for (int coinId = 0; coinId < model.collectedCoins.Count; coinId++) {
                if (model.collectedCoins[coinId].value.type == type) {
                    coin = model.collectedCoins[coinId];
                    return true;
                }
            }
            
            coin = null;
            return false;
        }
        
        public static void RemoveFromStack(this PlayerModel model, CoinModel coin) {
            int id = model.collectedCoins.IndexOf(coin);
            model.collectedCoins.RemoveAt(id);
            
            for (int i = id; i < model.collectedCoins.Count; i++) {
                model.collectedCoins[i].transform.localPosition = Vector3.up * (i * model.data.coinStackSpacing);
            }
        }
    }
}