using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace MVC.Contexts {
    public static class ProjectContext {
        public static ProjectData data { get; private set; }
        public static SceneContext scene { get; private set; }
        
        private static Dictionary<string, SceneContext> _contexts;
        private static Dictionary<int, List<SceneContext>> _sceneContexts;
        
        private const int _NULL_SCENE_ID = 1;
        private const int _LOAD_ITERATION = 250;
        
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void CreateContext() {
            data = new ProjectData();
            
            _contexts = new Dictionary<string, SceneContext>();
            _sceneContexts = new Dictionary<int, List<SceneContext>>();
        }
        
        public static bool TryGetContext(string contextKey, out SceneContext context) => _contexts.TryGetValue(contextKey, out context);
        
        public static async UniTask LoadScene(int sceneBuildIndex, bool clearAssets = false) {
            int currentSceneId = SceneManager.GetActiveScene().buildIndex;
            
            RemoveContexts(currentSceneId);
            
            await UniTask.Delay(_LOAD_ITERATION, true);
            
            if (currentSceneId == sceneBuildIndex || clearAssets) {
                AsyncOperation loadNull = SceneManager.LoadSceneAsync(_NULL_SCENE_ID, LoadSceneMode.Additive);
                
                do {
                    await UniTask.Delay(_LOAD_ITERATION, true);
                } while (loadNull.isDone == false);
                
                AsyncOperation unloadCurrent = SceneManager.UnloadSceneAsync(currentSceneId);
                
                if (unloadCurrent == null) {
                    Debug.LogError("Unity internal unload scene error!");
                    return;
                }
                
                do {
                    await UniTask.Delay(_LOAD_ITERATION, true);
                } while (unloadCurrent.isDone == false);
                
                if (clearAssets) {
                    AsyncOperation unloadAssets = Resources.UnloadUnusedAssets();
                    
                    do {
                        await UniTask.Delay(_LOAD_ITERATION, true);
                    } while (unloadAssets.isDone == false);
                }
            }
            
            AsyncOperation loadScene = SceneManager.LoadSceneAsync(sceneBuildIndex, LoadSceneMode.Single);
            
            if (loadScene == null) {
                Debug.LogError("Unity internal load scene error!");
                return;
            }
            
            do {
                await UniTask.Delay(_LOAD_ITERATION, true);
            } while (loadScene.isDone == false);
        }
        
        public static void AddContext<T>(T context, int sceneId) where T : SceneContext {
            if (_contexts.TryAdd(context.key, context) == false) {
                return;
            }
            
            if (_sceneContexts.TryGetValue(sceneId, out List<SceneContext> list)) {
                if (list.Contains(context) == false) {
                    list.Add(context);
                }
            } else {
                _sceneContexts.Add(sceneId, new List<SceneContext>() { context });
            }
            
            scene = context;
            context.Create();
            context.Init();
        }
        
        public static void RemoveContext<T>(T context, int sceneId) where T : SceneContext {
            if (context is IGlobalContext) {
                return;
            }
            
            if (_sceneContexts.TryGetValue(sceneId, out List<SceneContext> list)) {
                if (list.Contains(context)) {
                    list.Remove(context);
                }
            }
            
            _contexts.Remove(context.key);
            data.Remove(context.key);
        }
        
        private static void RemoveContexts(int sceneBuildIndex) {
            if (_sceneContexts.TryGetValue(sceneBuildIndex, out List<SceneContext> contexts) == false) {
                return;
            }
            
            SceneContext[] contextsArray = contexts.ToArray();
            
            for (int contextId = 0; contextId < contextsArray.Length; contextId++) {
                contextsArray[contextId].Remove();
            }
            
            contexts.Clear();
            
            _sceneContexts.Remove(sceneBuildIndex);
        }
    }
}