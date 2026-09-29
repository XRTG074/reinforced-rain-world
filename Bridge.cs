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

        public static string ReadData()
        {
            try
            {
                return reader.ReadLine();
            }
            catch
            {
                return "error";
            }
        }
    }
}
