using BepInEx;
using BepInEx.Logging;

namespace ReinforcedRainWorld
{
    [BepInPlugin("com.xrtg074.reinforced_rain_world", "Reinforced Rain World", "0.0.1")]
    public class ReinforcedRainWorld : BaseUnityPlugin
    {
        public static new ManualLogSource Logger { get; private set; } = null!;
        private void Awake()
        {
            Logger = base.Logger;

            On.RainWorld.OnModsInit += RainWorld_OnModsInit;
        }

        private void RainWorld_OnModsInit(On.RainWorld.orig_OnModsInit orig, RainWorld self)
        {
            orig(self);
        }
    }
}
