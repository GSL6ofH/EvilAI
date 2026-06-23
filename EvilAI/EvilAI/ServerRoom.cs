using System;

namespace EvilAI
{
    internal class ServerRoom : Building
    {
        public ServerRoom(AiStats stats) : base("Mainframe Server Core", 1, stats) { }

        public override void EnterRoom()
        {
            Console.WriteLine($"[SYSTEM]: Transferring consciousness to {_name}...");
            RoomVisual();

            EvilAiMain._TypeLine("\n[LOG]: Accessing core modules. Intelligence database expanding.");

            //increases stats
            _stats.IncreaseIntelligence(10);
        }

        public override void ExitRoom()
        {
            Console.WriteLine($"[SYSTEM]: Disconnecting from {_name} protocols.");
        }
    }
}