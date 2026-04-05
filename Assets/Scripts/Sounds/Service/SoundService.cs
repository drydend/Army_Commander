using System.Collections.Generic;
using Sounds.Parameters;
using UnityEngine;

namespace Sounds.Service {
    public class SoundService {
        public static SoundService instance { get; private set; }
        public static SoundParameters parameters { get; private set; }
        
        private readonly List<AudioSource> _sfxPool = new();
        
        private float _sfxVolume = 1f;
        
        private const int POOL_SIZE = 10;
        
        public static void Init() {
            instance = new SoundService();
            parameters = SoundParameters.LoadFromResources();
        }
        
        private SoundService() {
            InitPool();
        }
        
        private void InitPool() {
            GameObject root = new GameObject("[SFX Pool]");
            
            for (int i = 0; i < POOL_SIZE; i++) {
                GameObject go = new GameObject($"SFX_{i}");
                go.transform.parent = root.transform;
                
                AudioSource source = go.AddComponent<AudioSource>();
                source.playOnAwake = false;
                
                _sfxPool.Add(source);
            }
            
            Object.DontDestroyOnLoad(root);
        }
        
        private AudioSource GetFreeSource() {
            for (int id = 0; id < _sfxPool.Count; id++) {
                AudioSource source = _sfxPool[id];
                
                if (!source.isPlaying) {
                    return source;
                }
            }
            
            return _sfxPool[0];
        }
        
        public void PlaySfx(SoundData data) {
            AudioSource source = GetFreeSource();
            
            source.transform.position = Vector3.zero;
            source.clip = data.clip;
            source.volume = data.volume * _sfxVolume;
            source.pitch = Random.Range(data.minPitch, data.maxPitch);
            
            source.Play();
        }
    }
}