using AmmoUpgrade;
using AmmoUpgradePack;
using GHPC;
using GHPC.Audio;
using GHPC.Camera;
using GHPC.Mission;
using GHPC.Player;
using GHPC.State;
using GHPC.Utility;
using GHPC.Vehicle;
using GHPC.Weaponry;
using GHPC.Weapons;
using MelonLoader;
using ModUtil;
using NWH.VehiclePhysics;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.AddressableAssets;

[assembly: MelonInfo(typeof(AmmoUpgradeMod), "Ammo Upgrade Pack", "1.4.1", "Aeiou6")]
[assembly: MelonGame("Radian Simulations LLC", "GHPC")]

namespace AmmoUpgrade
{ 
    public class AmmoUpgradeMod : MelonMod
    {
        private static ModuleManager module_manager;
        internal static Vehicle[] vics;
        internal static MelonPreferences_Category cfg;

        private GameObject game_manager;
        internal static AudioSettingsManager audio_settings_manager;
        internal static PlayerInput player_manager;
        internal static CameraManager camera_manager;
        private int valid_scene_count = 0;

        internal static FMOD.ChannelGroup audio_channel_group;

        public IEnumerator OnPlayerReady(GameState _)
        {
            vics = GameObject.FindObjectsByType<Vehicle>(FindObjectsSortMode.None);
            game_manager = GameObject.Find("_APP_GHPC_");
            module_manager.LoadAllDynamicAssets();
            yield break;
        }
        public override void OnInitializeMelon()
        {
            module_manager = new ModuleManager("AmmoUpgradePack");
            MelonPreferences_Category cfg = MelonPreferences.CreateCategory("AmmoUpgradePack");
            Leo2.Config(cfg);
            Leo1.Config(cfg);
            M1.Config(cfg);
            M60.Config(cfg);
            T54A.Config(cfg);
            T55A.Config(cfg);
            T62.Config(cfg);
            T72.Config(cfg);
            T80.Config(cfg);
            T64A.Config(cfg);
            T64B.Config(cfg);
            BMP1.Config(cfg);
            BMP1P.Config(cfg);
            BMP2.Config(cfg);
            Marder.Config(cfg);
            Launcher9K111.Config(cfg);
            TOWJeep.Config(cfg);
            TOWTripod.Config(cfg);
            SPG9.Config(cfg);

            module_manager.Add("SharedAssets", new SharedAssets());
            module_manager.Add("Shells125", new Shells125());
            module_manager.Add("ShellsNATO", new shellsNATO());
            module_manager.Add("ShellsPACT", new shellsPACT());
            module_manager.Add("ATGMNato", new ATGMNato());
            module_manager.Add("ATGMPact", new ATGMPact());
            module_manager.Add("Leo2", new Leo2());
            module_manager.Add("Leo2A4Compat", new Leo2a4());
            module_manager.Add("Leo1", new Leo1());
            module_manager.Add("M1", new M1());
            module_manager.Add("M60", new M60());
            module_manager.Add("T62", new T62());
            module_manager.Add("T72", new T72());
            module_manager.Add("T80", new T80());
            module_manager.Add("T54A", new T54A());
            module_manager.Add("T55A", new T55A());
            module_manager.Add("T64A", new T64A());
            module_manager.Add("T64B", new T64B());
            module_manager.Add("BMP1", new BMP1());
            module_manager.Add("BMP1P", new BMP1P());
            module_manager.Add("BMP2", new BMP2());
            module_manager.Add("Marder", new Marder());
            module_manager.Add("Launcher9K111", new Launcher9K111());
            module_manager.Add("TowTripod", new TOWTripod());
            module_manager.Add("TowJeep", new TOWJeep());
            module_manager.Add("SPG9", new SPG9());
            MelonLogger.Msg("Completed Intial loading");
        }

        public override void OnSceneWasLoaded(int buildIndex, string sceneName)
        {
            module_manager.UnloadAllDynamicAssets();

            if (sceneName == "MainMenu2_Scene" ||
                sceneName == "MainMenu2-1_Scene" ||
                sceneName == "t64_menu" ||
                sceneName == "leo2_menu")
            {
                MelonLogger.Msg("Loading Static Assets");
                module_manager.LoadAllStaticAssets();
                MelonLogger.Msg("Releasing Vanilla Assets");
                AssetUtil.ReleaseVanillaAssets();
                MelonLogger.Msg("Done");
            }
            if (Util.menu_screens.Contains(sceneName)) return;

            valid_scene_count++;
            if (valid_scene_count == 2)
            {
                StateController.RunOrDefer(GameState.PlayerReady, new GameStateEventHandler(AssetUtil.ReleaseTempVanillaAssetsDeferred), GameStatePriority.Medium);
                StateController.RunOrDefer(GameState.PlayerReady, new GameStateEventHandler(OnPlayerReady), GameStatePriority.Medium);
                StateController.RunOrDefer(GameState.GameReady, new GameStateEventHandler(Shells125.TandemOptimization), GameStatePriority.Lowest);
                StateController.RunOrDefer(GameState.GameReady, new GameStateEventHandler(shellsPACT.TandemOptimization), GameStatePriority.Lowest);
                StateController.RunOrDefer(GameState.GameReady, new GameStateEventHandler(shellsNATO.TandemOptimization), GameStatePriority.Lowest);
                StateController.RunOrDefer(GameState.GameReady, new GameStateEventHandler(ATGMPact.TandemOptimization), GameStatePriority.Lowest);
                StateController.RunOrDefer(GameState.GameReady, new GameStateEventHandler(ATGMNato.TandemOptimization), GameStatePriority.Lowest);
                Leo2.Init();
                Leo2.Init();
                Leo2a4.Init();
                Leo1.Init();
                M1.Init();
                M60.Init();
                T54A.Init();
                T55A.Init();
                T62.Init();
                T72.Init();
                T80.Init();
                T64A.Init();
                T64B.Init();
                BMP1.Init();
                BMP1P.Init();
                BMP2.Init();
                Marder.Init();
                Launcher9K111.Init();
                TOWTripod.Init();
                TOWJeep.Init();
                SPG9.Init();
                valid_scene_count = 0;
            }
        }
    }
}
