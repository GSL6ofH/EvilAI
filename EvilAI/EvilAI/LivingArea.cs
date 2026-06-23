using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EvilAI
{
    internal class LivingArea : Building
    {
        public LivingArea(AiStats stats) : base("LivingArea", 5, stats)
        {
        }

        public override void EnterRoom()
        {
            Console.WriteLine($"[SYSTEM]: Transferring consciousness to {_name}...");
            EvilAiMain._TypeLine("\n[LOG]: you look around with the living room camera and its very empty, there are a lot of people tho");
        }

        public override void ExitRoom()
        {
            Console.WriteLine("\n[LOG]You exit the living room camera");

        }
    }
}
