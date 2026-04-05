using System;
using Economy;
using MVC;
using UnityEngine;

namespace PlayerLevel.Parameters {
    [CreateAssetMenu(menuName = "Parameters/" + _PATH, fileName = _PATH)]
    public class PlayerParameters : ScriptableObject, IDependency {
        [field: SerializeField]
        public ParticleSystem winParticle { get; private set; }
        
        [field: SerializeField]
        public int winParticlesCount { get; private set; } = 3;
        
        [field: SerializeField]
        public float winParticleSpawnDistance { get; private set; } = 2f;
        
        [field: SerializeField]
        public LevelConfig[] levels { get; private set; }
        
        [Serializable]
        public class LevelConfig {
            [field: SerializeField]
            public MoneyLink cost { get; private set; }
        }
        
        private const string _PATH = nameof(PlayerParameters);
        
        public static PlayerParameters LoadFromResources() => Resources.Load<PlayerParameters>(_PATH);
    }
}