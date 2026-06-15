namespace Utils
{
    public static class Utils
    {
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

        public static int[] TileToArray(Room.Tile tile)
        {
            if (tile == null)
            {
                return [-1, -1];
            }

            return [
                tile.horizontalBeam ? 1 : 0,
                tile.verticalBeam ? 1 : 0
            ];
        }
    }
}
