using System.Collections.Generic;
using MVC.Contexts;
using MVC.Controllers;

namespace MVC.Extensions {
    public static class ControllerExtension {
        public static T2 Connect<T1, T2>(this T1 system, T2 controller) where T1 : IController where T2 : IController {
            string contextKey = ProjectContext.scene.key;
            
            if (ProjectContext.TryGetContext(contextKey, out SceneContext context)) {
                context.Connect(system, controller);
            }
            
            return controller;
        }
        
        public static void Connect<T1>(this T1 system, List<IController> controllers) where T1 : IController {
            string contextKey = ProjectContext.scene.key;
            
            if (ProjectContext.TryGetContext(contextKey, out SceneContext context)) {
                for (int controllerId = 0; controllerId < controllers.Count; controllerId++) {
                    context.Connect(system, controllers[controllerId]);
                }
            }
        }
        
        
        public static void Connect<T1>(this T1 system, IController[] controllers) where T1 : IController {
            string contextKey = ProjectContext.scene.key;
            
            if (ProjectContext.TryGetContext(contextKey, out SceneContext context)) {
                for (int controllerId = 0; controllerId < controllers.Length; controllerId++) {
                    context.Connect(system, controllers[controllerId]);
                }
            }
        }
        
        public static void Disconnect<T1, T2>(this T1 system, T2 controller) where T1 : IController where T2 : IController {
            string contextKey = ProjectContext.scene.key;
            
            if (ProjectContext.TryGetContext(contextKey, out SceneContext context)) {
                context.Disconnect(system, controller);
            }
        }
        
        public static void Disconnect<T1>(this T1 system, List<IController> controllers) where T1 : IController {
            string contextKey = ProjectContext.scene.key;
            
            if (ProjectContext.TryGetContext(contextKey, out SceneContext context)) {
                for (int controllerId = 0; controllerId < controllers.Count; controllerId++) {
                    context.Disconnect(system, controllers[controllerId]);
                }
            }
        }
        
        public static void Disconnect<T1>(this T1 system, IController[] controllers) where T1 : IController {
            string contextKey = ProjectContext.scene.key;
            
            if (ProjectContext.TryGetContext(contextKey, out SceneContext context)) {
                for (int controllerId = 0; controllerId < controllers.Length; controllerId++) {
                    context.Disconnect(system, controllers[controllerId]);
                }
            }
        }
    }
}