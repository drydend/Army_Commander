using MVC;
using UnityEngine;

namespace Coins.Parameters {
    [CreateAssetMenu(menuName = "Parameters/" + _PATH, fileName = _PATH)]
    public class CoinParameters : ScriptableObject, IDependency {
        [field: SerializeField]
        public float spawnJumpHeight { get; private set; } = 3f;
        
        [field: SerializeField]
        public float jumpPower { get; private set; } = 2.5f;
        
        [field: SerializeField]
        public int jumps { get; private set; } = 1;
        
        [field: SerializeField]
        public float jumpDuration { get; private set; } = 0.6f;
        
        [field: SerializeField]
        public float collectDuration { get; private set; }
        
        private const string _PATH = nameof(CoinParameters);
        
        public static CoinParameters LoadFromResources() => Resources.Load<CoinParameters>(_PATH);
    }
}