using MVC;
using UnityEngine;

namespace Sounds.Parameters {
    [CreateAssetMenu(menuName = "Parameters/" + _PATH, fileName = _PATH)]
    public class SoundParameters : ScriptableObject, IDependency {
        [field: SerializeField]
        public SoundData coinCollect { get; private set; }
        
        [field: SerializeField]
        public SoundData coinSpend { get; private set; }
        
        [field: SerializeField]
        public SoundData battleStart { get; private set; }
        
        [field: SerializeField]
        public SoundData winSound { get; private set; }
        
        [field: SerializeField]
        public SoundData shoot { get; private set; }
        
        [field: SerializeField]
        public SoundData upgradeSound { get; private set; }
        
        [field: SerializeField]
        public SoundData buildingSpawnSound { get; private set; }
        
        private const string _PATH = nameof(SoundParameters);
        
        public static SoundParameters LoadFromResources() => Resources.Load<SoundParameters>(_PATH);
    }
}