using System.Reflection;
using UnityEngine;

namespace Utils
{
    public static class Utils
    {
        public static ProcessManager processManager;
        public static RainWorldGame rainWorldGame;
        public static MethodInfo postSwitchMainProcess;

        public static Room.Tile[,] ObserveTiles(Room currentRoom, int[] relativePos, int radius)
        {
            Room.Tile[,] tiles = new Room.Tile[radius * 2 + 1, radius * 2 + 1];

            for (int i = relativePos[0] - radius; i <= relativePos[0] + radius; i++)
            {
                for (int j = relativePos[1] - radius; j <= relativePos[1] + radius; j++)
                {
                    if (i < 0 || i >= currentRoom.Tiles.GetLength(0))
                    {
                        continue;
                    }
                    if (j < 0 || j >= currentRoom.Tiles.GetLength(1))
                    {
                        continue;
                    }
                    tiles[i - (relativePos[0] - radius), j - (relativePos[1] - radius)] = currentRoom.Tiles[i, j];
                }
            }

            return tiles;
        }

        public static float[] TileToArray(Room.Tile tile)
        {
            if (tile == null)
            {
                return [-1, -1, -1];
            }

            return [
                tile.horizontalBeam ? 1 : 0,
                tile.verticalBeam ? 1 : 0,
                tile.IsSolid() ? 1 : 0
            ];
        }

        public static void TeleportToTile(Creature target, RWCustom.IntVector2 pos)
        {
            Vector2 targetPos = target.room.MiddleOfTile(pos);

            for (int i = 0; i < target.bodyChunks.Length; i++)
            {
                target.bodyChunks[i].pos = targetPos;
                target.bodyChunks[i].lastPos = targetPos;
                target.bodyChunks[i].vel = Vector2.zero;
            }
        }

        public static void RestartSession()
        {
            rainWorldGame.ShutDownProcess();
            postSwitchMainProcess.Invoke(processManager, new object[] { ProcessManager.ProcessID.Game });
        }
    }
}
