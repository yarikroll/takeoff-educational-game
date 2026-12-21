using System;
using System.Reflection;
using Jundroo.SimplePlanes.ModTools.Interfaces;
using UnityEngine;
using GameScenes = Assets.Scripts.Scenes.SceneManager;

namespace Takeoff
{
    public sealed class SchoolHost : MonoBehaviour
    {
        private static SchoolHost? _instance;
        private bool _blocked;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        public static void Initialize()
        {
            if (_instance != null) return;
            var host = new GameObject("takeoff-educational-game");
            DontDestroyOnLoad(host);
            _instance = host.AddComponent<SchoolHost>();
            host.AddComponent<FlightSchool>();
            Debug.Log("[takeoff-educational-game] Ready.");
        }

        private void LateUpdate() => BlockControls(FlightSchool.PanelOpen);
        private void OnDestroy() => BlockControls(false);
        private void BlockControls(bool block)
        {
            if (_blocked == block) return;
            _blocked = block;
            var method = block ? "IndependentDialogOpened" : "IndependentDialogClosed";
            SimplePlanesBridge.GameType("Scripts.Gui.DialogBase")?.GetMethod(method,
                BindingFlags.Public | BindingFlags.Static)?.Invoke(null, new object[] { this });
        }
    }

    internal static class SimplePlanesBridge
    {
        internal static Type? GameType(string name) => typeof(GameScenes).Assembly.GetType("Assets." + name);
        private const BindingFlags Flags = BindingFlags.Public | BindingFlags.NonPublic;
        private static object? Current(Type? t, string property) =>
            t?.GetProperty(property, Flags | BindingFlags.Static)?.GetValue(null);
        private static object? Read(object? context, string property) =>
            context?.GetType().GetProperty(property, Flags | BindingFlags.Instance)?.GetValue(context);
        private static object? Level => Current(GameType("Scripts.Levels.LevelBase"), "CurrentLevel");
        public static bool IsInFlightLevel => Level != null;
        public static bool IsInDesigner => Current(GameType("Game.Game"), "InPlaneDesigner") is true ||
            UnityEngine.SceneManagement.SceneManager.GetActiveScene().name == "Designer";

        public static void OpenDesigner()
        {
            if (Read(Current(GameType("Game.Game"), "Instance"), "SceneManager") is GameScenes manager)
                manager.LoadDesigner();
        }

        public static IAircraftScript? GetPlayerAircraft() => Read(Level, "PlayerControlledAircraft") as IAircraftScript;

        public static IAircraftScript? GetDesignerAircraft()
        {
            if (!IsInDesigner) return null;
            var type = GameType("Scripts.Designer.DesignerScript");
            if (type == null) return null;
            var designer = Read(UnityEngine.Object.FindObjectOfType(type), "Designer");
            return Read(designer, "Aircraft") as IAircraftScript;
        }

        public readonly struct Telemetry
        {
            public readonly double MassKg;
            public Telemetry(double kg) => MassKg = kg;
        }

        public static Telemetry ReadLiveTelemetry(IAircraftScript craft)
        {
            double mass = 0;
            foreach (var body in craft.Bodies)
                if (body?.RigidBody != null) mass += body.RigidBody.mass / .01;
            return new Telemetry(mass > 0 ? mass : craft.GetStats(AircraftStats.LoadedWeight));
        }
    }
}
