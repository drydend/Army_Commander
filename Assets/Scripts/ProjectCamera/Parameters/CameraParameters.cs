using MVC;
using UnityEngine;

namespace ProjectCamera.Parameters {
    [CreateAssetMenu(menuName = "Parameters/" + _PATH, fileName = _PATH)]
    public class CameraParameters : ScriptableObject, IDependency {
        [field: SerializeField]
        public Vector3 followOffset { get; private set; }
        
        [field: SerializeField]
        public Vector3 defaultRotation { get; private set; }
        
        
        private const string _PATH = nameof(CameraParameters);
        
        public static CameraParameters LoadFromResources() => Resources.Load<CameraParameters>(_PATH);
    }
}