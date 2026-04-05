using System;
using MVC.Controllers;
using MVC.Loop;
using Sounds.Service;

namespace Sounds.Controllers {
    public class SoundServiceInitController : IController, IBeginPlay {
        public void BeginPlay() => SoundService.Init();
    }
}