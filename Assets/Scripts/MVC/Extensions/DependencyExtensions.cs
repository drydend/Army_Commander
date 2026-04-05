using System;
using System.Collections.Generic;
using MVC.Loop;

namespace MVC.Extensions {
    public static class DependencyExtensions {
        public static void TryUnload<T>(this IEnumerable<T> collection) {
            foreach (T item in collection) {
                if (item is IUnload unload) {
                    unload.Unload();
                }
            }
        }
        
        public static void TryInit<T>(this IEnumerable<T> collection) {
            foreach (T item in collection) {
                if (item is IInit init) {
                    init.Init();
                }
            }
        }
        
        public static void TryBeginPlay<T>(this IEnumerable<T> collection) {
            foreach (T item in collection) {
                if (item is IBeginPlay beginPlay) {
                    beginPlay.BeginPlay();
                }
            }
        }
        
        public static void TryResolve<T>(this IEnumerable<T> collection) {
            foreach (T item in collection) {
                if (item is IApplyResolving resolve) {
                    resolve.ApplyResolving();
                }
            }
        }
    }
}