using MVC;
using Reactivity.Fields;
using UnityEngine;

namespace ProjectCamera.Models {
    public class CameraModel : IDependency {
        public Observed<Vector3> position;
        public Observed<Quaternion> rotation;
        
        public Camera main;
        public Camera uiCamera;
    }
}