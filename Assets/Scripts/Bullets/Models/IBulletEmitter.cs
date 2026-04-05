using Global;
using MVC;
using Reactivity.Fields;
using UnityEngine;

namespace Bullets.Models {
    public interface IBulletEmitter : IPosition, IDependency {
        Observed<ITarget> target { get; set; }
        Observed<Vector3> lookDirection { get; set; }
    }
}