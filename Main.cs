using System;
using BepInEx;
using BepInEx.Logging;
using UnityEngine;

namespace ReinforcedRainWorld
{
    [Serializable]
    public class Observation
    {
        public long step;
    }
    [Serializable]
    public class Actions
    {
        public long step;
    }
    
    [BepInPlugin("com.xrtg074.reinforced_rain_world", "Reinforced Rain World", "0.0.1")]
    public class ReinforcedRainWorld : BaseUnityPlugin
    {
        public static new ManualLogSource Logger { get; private set; } = null!;
        private long currStep = -1;

        private void Awake()
        {
            Logger = base.Logger;

            On.RainWorld.OnModsInit += RainWorld_OnModsInit;
            
            On.Player.Update += CollectObservations;
        }

        private void RainWorld_OnModsInit(On.RainWorld.orig_OnModsInit orig, RainWorld self)
        {
            Bridge.Bridge.InitBridge();

            orig(self);
        }

        private void CollectObservations(On.Player.orig_Update orig, Player self, bool eu)
        {
            currStep++;

            Observation currentObservation = new Observation { step = currStep };
            Bridge.Bridge.SendData(JsonUtility.ToJson(currentObservation));

            string actions = Bridge.Bridge.ReadData();

            if (actions != "error")
            {
                Actions currentActions = JsonUtility.FromJson<Actions>(actions);
            }

            orig(self, eu);
        }
    }
}
