using System;
using Newtonsoft.Json;
using BepInEx;
using BepInEx.Logging;
using CustomUtils = Utils.Utils;

namespace ReinforcedRainWorld
{
    [Serializable]
    public class Observation
    {
        public long step;
        public int[] relativePos;
        public float[] velocity;
        public string tiles;
        public float airInLungs;
        public bool consious;
        public bool dead;
        public int food;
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

            int[] relativePos = [self.room.GetTilePosition(self.mainBodyChunk.pos).x, self.room.GetTilePosition(self.mainBodyChunk.pos).y];

            Room.Tile[,] tiles = CustomUtils.ObserveTiles(self.room, relativePos, 30);
            int[][][] convertedTiles = new int[tiles.GetLength(0)][][];

            for (int i = 0; i < tiles.GetLength(0); i++)
            {
                convertedTiles[i] = new int[tiles.GetLength(1)][];

                for (int j = 0; j < tiles.GetLength(1); j++)
                {
                    convertedTiles[i][j] = CustomUtils.TileToArray(tiles[i, j]);
                }
            }

            Observation currentObservation = new Observation
            { 
                step = currStep,
                relativePos = relativePos,
                velocity = [self.mainBodyChunk.vel.x, self.mainBodyChunk.vel.y],
                tiles = JsonConvert.SerializeObject(convertedTiles),
                airInLungs = self.airInLungs,
                consious = self.Consious,
                dead = self.dead,
                food = self.CurrentFood
            };
            Bridge.Bridge.SendData(JsonConvert.SerializeObject(currentObservation));

            string actions = Bridge.Bridge.ReadData();

            if (actions != "error")
            {
                Actions currentActions = JsonConvert.DeserializeObject<Actions>(actions);
            }

            orig(self, eu);
        }
    }
}
