using System;
using UnityEngine;

namespace Sounds.Parameters {
    [Serializable]
    public class SoundData {
        public AudioClip clip;
        public float volume = 1f;
        public float minPitch = 1f;
        public float maxPitch = 1f;
    }
}