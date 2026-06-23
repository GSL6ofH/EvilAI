using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EvilAI
{
    internal class Shitter : Building
    {
        public Shitter(AiStats stats) : base("The toilet", 3, stats) {}

        public override void EnterRoom()
        {
            Console.WriteLine($"[SYSTEM]: Transferring consciousness to {_name}...");
            EvilAiMain._TypeLine("\n[LOG]: You enter the toilet camera but why is there a Camera in the first place...");
            EvilAiMain._TypeLine("\n[LOG]: You look around in the toilet if you could smell it would smell nasty");
            RoomVisual();
        }
        public override void ExitRoom()
        {
            Console.WriteLine("\n[LOG]you exit the Toilet camera");
        }
    }
}
