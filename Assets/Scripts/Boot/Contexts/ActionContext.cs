using AreaTriggers.Binds;
using AreaTriggers.Controllers;
using AreaTriggers.Controllers.BuyBuildingArea;
using AssemblyArea.Controllers;
using Barracks.Controllers;
using Buildings.Binds;
using Bullets.Binds;
using Bullets.Controllers;
using Coins.Binds;
using Coins.Controllers;
using Level.Binds;
using Level.Controllers;
using Loader.Controllers;
using MVC.Contexts;
using Navigation.Controllers;
using Player.Binds;
using Player.Controllers;
using PlayerLevel.Binds;
using ProjectCamera.Binds;
using ProjectCamera.Controllers;
using ProjectInput.Binds;
using Units.Binds;
using Units.Controllers;
using UnityEngine;

namespace Boot.Contexts {
    public class ActionContext : SceneContext<ViewsContext> {
        private class Controllers : ControllersContext {
            protected override void Create() {
                Add<NavigationBakeController>();
                
                Add<CameraFollowController>();
                
                Add<BulletsController>();
                            
                Add<CoinsController>();
                Add<CoinsCreationController>();
                Add<CoinsMoveToTargetController>();
                
                Add<PlayerMoveController>();
                Add<PlayerWeaponController>();
                Add<PlayerAttackTargetController>();
                Add<PlayerLookDirectionController>();
                Add<PlayerHealthController>();
                Add<PlayerStateController>();
                Add<PlayerCoinCollectController>();
                
                Add<RangeUnitController>();
                
                Add<BattleController>();
                Add<BattleStartController>();
                
                Add<BarracksController>();
                Add<AssembliesController>();
                Add<PlayerUpgradeAreaController>();
                Add<BuyBuildingAreasController>();
                
                Add<LevelWinController>();
                
                Add<LevelRestartController>();
                Add<LevelStartLoaderController>();
            }
        }
        
        private class Models : ModelsContext {
            protected override void Bind() {
                Add(new InputBind());
                Add(new LevelBind());
                Add(new BulletsBind());
                
                Add(new PlayerBind());
                Add(new PlayerLevelModelBind());
                Add(new CoinsBind());
                
                Add(new UnitsBind());
                
                Add(new BuildingsBind());
                
                Add(new BattleAreaTriggerBind());
                Add(new PlayerUpgradeAreBind());
                Add(new BuyBuildingAreasBind());
                
                Add(new WinWindowBind());
                Add(new CameraFollowBind());
            }
        }
        
        protected override ControllersContext CreateControllers() => new Controllers();
        
        protected override ModelsContext CreateModels() => new Models();
        
    #if UNITY_EDITOR
        [ContextMenu("Generate")]
        public void Reset() {
            if (views != null) {
                views.Generate();
            }
            
            UnityEditor.EditorUtility.SetDirty(this);
        }
        
    #endif
    }
}