using System;
using System.IO;
using System.Net.Sockets;
using System.Text;
using RRW = ReinforcedRainWorld.ReinforcedRainWorld;

namespace Bridge
{
    public static class Bridge
    {
        private static TcpClient? client;
        private static NetworkStream? stream;
        private static StreamReader? reader;

        private static byte[] dataBytes = new byte[(10 + (RRW.tilesRadius * 2 + 1) * (RRW.tilesRadius * 2 + 1) * 3) * 4];

        public static void InitBridge()
        {
            try
            {
                client = new TcpClient();
                client.NoDelay = false;

                client.ReceiveTimeout = 0;
                client.SendTimeout = 0;

                client.Connect("127.0.0.1", 7474);

                stream = client.GetStream();

                reader = new StreamReader(stream, Encoding.UTF8);

                RRW.Logger.LogInfo("Bridge init complete");
            }
            catch (Exception error)
            {
                RRW.Logger.LogError(error.ToString().Replace("\0", ""));
            }
        }

        public static void SendData(float[] data)
        {
            dataBytes = new byte[(10 + (RRW.tilesRadius * 2 + 1) * (RRW.tilesRadius * 2 + 1) * 3) * 4];

            Buffer.BlockCopy(data, 0, dataBytes, 0, data.Length * 4);

            stream.Write(dataBytes, 0, data.Length * 4);
        }

        public static RRW.Actions ReadData()
        {
            try
            {
                byte[] headerBuffer = ReadBytes(4);
                int dataSize = BitConverter.ToInt32(headerBuffer, 0);

                byte[] dataBuffer = ReadBytes(dataSize);

                RRW.Actions actions = new RRW.Actions();

                actions.horizontalMovement = BitConverter.ToInt32(dataBuffer, 0) - 1;
                actions.verticalMovement = BitConverter.ToInt32(dataBuffer, 4) - 1;
                actions.jump = BitConverter.ToInt32(dataBuffer, 8) == 1;
                actions.pickup = BitConverter.ToInt32(dataBuffer, 12) == 1;
                actions.thrw = BitConverter.ToInt32(dataBuffer, 16) == 1;
                actions.reset = BitConverter.ToInt32(dataBuffer, 20) == 1;

                if (actions.reset)
                {
                    actions.shouldTeleport = BitConverter.ToInt32(dataBuffer, 24) == 1;
                    actions.restartSession = BitConverter.ToInt32(dataBuffer, 28) == 1;
                    actions.customTarget = BitConverter.ToInt32(dataBuffer, 32) == 1;
                    actions.startPos = new int[] { BitConverter.ToInt32(dataBuffer, 36), BitConverter.ToInt32(dataBuffer, 40) };
                    actions.targetPos = new int[] { BitConverter.ToInt32(dataBuffer, 44), BitConverter.ToInt32(dataBuffer, 48) };
                    actions.tilesRadius = BitConverter.ToInt32(dataBuffer, 52);
                }

                return actions;
            }
            catch
            {
                return null;
            }
        }

        public static byte[] ReadBytes(int totalBytes)
        {
            byte[] buffer = new byte[totalBytes];
            int bytesLeft = totalBytes;

            while (bytesLeft > 0)
            {
                int nbytes = stream.Read(buffer, totalBytes - bytesLeft, bytesLeft);
                bytesLeft -= nbytes;
            }

            return buffer;
        }
    }
}
