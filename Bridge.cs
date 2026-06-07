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
        private static StreamWriter? writer;
        
        public static void InitBridge()
        {
            try
            {
                client = new TcpClient();
                client.NoDelay = true;

                client.Connect("127.0.0.1", 7474);

                stream = client.GetStream();

                reader = new StreamReader(stream, Encoding.UTF8);
                writer = new StreamWriter(stream, Encoding.UTF8);

                RRW.Logger.LogInfo("Bridge init complete");
            }
            catch (Exception error)
            {
                RRW.Logger.LogError(error.ToString().Replace("\0", ""));
            }
        }

        public static void SendData(string data)
        {
            try
            {
                writer.WriteLine(data);
                writer.Flush();
            }
            catch
            {
                
            }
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
