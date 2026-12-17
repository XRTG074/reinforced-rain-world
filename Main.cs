using System;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;
using BepInEx;
using BepInEx.Logging;
using CustomUtils = Utils.Utils;

namespace ReinforcedRainWorld
{
    [BepInPlugin("com.xrtg074.reinforced_rain_world", "Reinforced Rain World", "0.0.1")]
    public class ReinforcedRainWorld : BaseUnityPlugin
    {
        public class Actions
        {
            public int horizontalMovement;
            public int verticalMovement;
            public bool jump;
            public bool pickup;
            public bool thrw;
            public bool reset;
            public bool shouldTeleport;
            public bool restartSession;
            public bool customTarget;
            public int[] startPos;
            public int[] targetPos;
            public int tilesRadius;
        }

        public static new ManualLogSource Logger { get; private set; } = null!;

        public static int tilesRadius = 3;

        private float[] observation = new float[10 + (tilesRadius * 2 + 1) * (tilesRadius * 2 + 1) * 3];

        private int accelerateMode = 0;

        private int restartCnt = 4;
        private bool teleport;

        private RWCustom.IntVector2 startPos;
        public static Vector2 targetPos = new Vector2(-10, -10);
        public static Vector2 customTargetPos = new Vector2(10, 10);

        private bool customTarget = false;

        private FSprite targetSprite;

        private RoomCamera currentCamera;

        private Dictionary<string, bool> inputBuffer = new Dictionary<string, bool>()
        {
            {"accelerate", false}
        };

        private void Awake()
        {
            Logger = base.Logger;

            On.RainWorld.OnModsInit += RainWorld_OnModsInit;
            On.RainWorld.ProcessManagerInitializsation += ProcessManagerInit;
            On.RainWorldGame.ctor += RainWorldGameInit;
            On.RoomCamera.SpriteLeaser.ctor += TargetSpriteInit;

            On.RainWorldGame.Update += HandleInput;
            On.MainLoopProcess.RawUpdate += AccelerateWorld;
            On.Player.Update += AlwaysUpdate;
            On.Player.MovementUpdate += Step;
        }

        private void RainWorld_OnModsInit(On.RainWorld.orig_OnModsInit orig, RainWorld self)
        {
            Bridge.Bridge.InitBridge();

            orig(self);
        }

        private void ProcessManagerInit(On.RainWorld.orig_ProcessManagerInitializsation orig, RainWorld self)
        {
            orig(self);

            CustomUtils.processManager = self.processManager;
            CustomUtils.postSwitchMainProcess = typeof(ProcessManager)
                .GetMethod("PostSwitchMainProcess", BindingFlags.NonPublic | BindingFlags.Instance);
        }

        private void RainWorldGameInit(On.RainWorldGame.orig_ctor orig, RainWorldGame self, ProcessManager manager)
        {
            orig(self, manager);

            CustomUtils.rainWorldGame = self;
        }

        private void TargetSpriteInit(On.RoomCamera.SpriteLeaser.orig_ctor orig, RoomCamera.SpriteLeaser self, IDrawable obj, RoomCamera rCam)
        {
            currentCamera = rCam;

            orig(self, obj, rCam);

            if (targetSprite == null || restartCnt == 0)
            {
                if (targetSprite != null)
                {
                    Futile.stage.RemoveChild(targetSprite);
                }

                targetSprite = new FSprite("smallKarma9-9") { color = Color.white, scale = 1f};
                targetSprite.shader = rCam.game.rainWorld.Shaders["Hologram"];
                Futile.stage.AddChild(targetSprite);
            }
        }

        private void HandleInput(On.RainWorldGame.orig_Update orig, RainWorldGame self)
        {
            if (Input.GetKey(KeyCode.R) && !inputBuffer["accelerate_0"])
            {
                accelerateMode = 0;
            }
            if (Input.GetKey(KeyCode.T) && !inputBuffer["accelerate_1"])
            {
                accelerateMode = 1;
            }
            if (Input.GetKey(KeyCode.Y) && !inputBuffer["accelerate_2"])
            {
                accelerateMode = 2;
            }

            inputBuffer["accelerate_0"] = Input.GetKey(KeyCode.R);
            inputBuffer["accelerate_1"] = Input.GetKey(KeyCode.T);
            inputBuffer["accelerate_2"] = Input.GetKey(KeyCode.Y);

            orig(self);
        }

        private void AccelerateWorld(On.MainLoopProcess.orig_RawUpdate orig, MainLoopProcess self, float dt)
        {
            switch (accelerateMode)
            {
                case 0:
                    self.framesPerSecond = 40;
                    break;
                case 1:
                    self.framesPerSecond = 400;
                    break;
                case 2:
                    self.framesPerSecond = 40000;
                    break;
                default:
                    self.framesPerSecond = 40;
                    break;
            }

            orig(self, dt);
        }

        private void AlwaysUpdate(On.Player.orig_Update orig, Player self, bool eu)
        {
            orig(self, eu);

            if (self.stun >= 1 || self.dead || self.inShortcut)
            {
                self.MovementUpdate(eu);
            }
        }

        float rotation = 0;

        private void Update()
        {
            if (targetSprite != null && currentCamera != null)
            {
                targetSprite.SetPosition(new Vector2(targetPos.x - currentCamera.pos.x, targetPos.y - currentCamera.pos.y));
                targetSprite.rotation = rotation;
                rotation += 90f * Time.deltaTime;
                rotation %= 360f;
            }
        }

        private void Step(On.Player.orig_MovementUpdate orig, Player self, bool eu)
        {
            if (self.room == null)
            {
                return;
            }

            Actions actions = null;

            if (restartCnt > 3)
            {
                actions = Bridge.Bridge.ReadData();
            }

            if (actions != null)
            {
                if (actions.reset)
                {
                    if (actions.restartSession)
                    {
                        restartCnt = 0;
                        CustomUtils.RestartSession();
                    }
                    else if (actions.shouldTeleport)
                    {
                        restartCnt = 0;
                    }

                    customTarget = actions.customTarget;

                    startPos = new RWCustom.IntVector2(actions.startPos[0], actions.startPos[1]);
                    targetPos = new Vector2(actions.targetPos[0] * 20 + 10, actions.targetPos[1] * 20 + 10);
                    if (customTarget) targetPos = new Vector2(customTargetPos.x * 20 + 10, customTargetPos.y * 20 + 10);

                    teleport = actions.shouldTeleport;
                    tilesRadius = actions.tilesRadius;
                    observation = new float[10 + (tilesRadius * 2 + 1) * (tilesRadius * 2 + 1) * 3];
                }

                self.input[0].x = actions.horizontalMovement;
                self.input[0].y = actions.verticalMovement;
                self.input[0].jmp = actions.jump;
                self.input[0].pckp = actions.pickup;
                self.input[0].thrw = actions.thrw;
            }

            if (customTarget)
            {
                customTargetPos = new Vector2
                (
                    customTargetPos.x + Time.deltaTime * (Input.GetKey(KeyCode.D) ? 1 : 0) * 1000 - Time.deltaTime * (Input.GetKey(KeyCode.A) ? 1 : 0) * 1000,
                    customTargetPos.y + Time.deltaTime * (Input.GetKey(KeyCode.W) ? 1 : 0) * 1000 - Time.deltaTime * (Input.GetKey(KeyCode.S) ? 1 : 0) * 1000
                );
                targetPos = new Vector2(customTargetPos.x * 20 + 10, customTargetPos.y * 20 + 10);
            }

            if (self.stun < 1 && !self.dead && !self.inShortcut)
            {
                orig(self, eu);
            }

            if (actions != null || restartCnt < 4)
            {
                CollectObservations(orig, self);
            }
        }

        private void CollectObservations(On.Player.orig_MovementUpdate movementUpdate, Player self)
        {
            int[] relativePos = [self.room.GetTilePosition(self.mainBodyChunk.pos).x, self.room.GetTilePosition(self.mainBodyChunk.pos).y];

            observation[0] = relativePos[0];
            observation[1] = relativePos[1];
            observation[2] = self.mainBodyChunk.vel.x;
            observation[3] = self.mainBodyChunk.vel.y;
            observation[4] = self.airInLungs;
            observation[5] = self.Consious ? 1 : 0;
            observation[6] = self.dead ? 1 : 0;
            observation[7] = self.CurrentFood;
            observation[8] = !customTarget ? (targetPos.x - 10) / 20f : customTargetPos.x;
            observation[9] = !customTarget ? (targetPos.y - 10) / 20f : customTargetPos.y;

            int position = 10;

            Room.Tile[,] tiles = CustomUtils.ObserveTiles(self.room, relativePos, tilesRadius);

            for (int i = 0; i < tiles.GetLength(0); i++)
            {
                for (int j = 0; j < tiles.GetLength(1); j++)
                {
                    float[] tile = CustomUtils.TileToArray(tiles[i, j]);
                    foreach (var info in tile)
                    {
                        observation[position] = info;
                        position++;
                    }
                }
            }

            if (restartCnt < 4)
            {
                restartCnt++;

                if (teleport)
                {
                    CustomUtils.TeleportToTile(self, startPos);
                }

                if (restartCnt < 4)
                {
                    return;
                }
            }

            Bridge.Bridge.SendData(observation);

            if (self.dead)
            {
                Step(movementUpdate, self, false);
            }
        }
    }
}
