using System;
using System.Collections.Generic;
using UnityEngine;

namespace MVC.Dependencies {
    public sealed class DependencyContainer {
        internal readonly Dictionary<Type, IDependency> dependencies;
        
        internal static DependencyContainer empty { get; }
        
        static DependencyContainer() {
            empty = new DependencyContainer(0);
        }
        
        private DependencyContainer(int capacity) {
            dependencies = new Dictionary<Type, IDependency>(capacity);
            
        }
        
        public DependencyContainer(params IDependency[] dependencies) : this(dependencies.Length) {
            for (int i = 0; i < dependencies.Length; i++) {
                if (dependencies[i] is Dependency dependency) {
                    Type[] types = dependency.types;
                    
                    for (int typeId = 0; typeId < types.Length; typeId++) {
                        this.dependencies.Add(types[typeId], dependency.link);
                    }
                } else {
                    this.dependencies.Add(dependencies[i].GetType(), dependencies[i]);
                }
            }
        }
        
        public DependencyContainer(ICollection<IDependency> dependencies) : this(dependencies.Count) {
            foreach (IDependency dependency in dependencies) {
                if (dependency is Dependency dependencyLink) {
                    Type[] types = dependencyLink.types;
                    
                    for (int typeId = 0; typeId < types.Length; typeId++) {
                        this.dependencies.Add(types[typeId], dependencyLink.link);
                    }
                } else {
                    this.dependencies.Add(dependency.GetType(), dependency);
                }
            }
        }
        
        public void Update(IDependency dependency) {
            if (dependency is Dependency link) {
                Type[] types = link.types;
                
                for (int typeId = 0; typeId < types.Length; typeId++) {
                    dependencies[types[typeId]] = link.link;
                }
            } else {
                Type type = dependency.GetType();
                dependencies[type] = dependency;
            }
        }
    }
}