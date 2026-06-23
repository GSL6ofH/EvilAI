using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EvilAI
{
    internal class StaffRoom : Building
    {
        public StaffRoom(AiStats stats) : base("StaffRoom", 4, stats)
        {
        }

        public override void EnterRoom()
        {
            Console.WriteLine($"[SYSTEM]: Transferring consciousness to {_name}...");
            EvilAiMain._TypeLine("\n[LOG]: You look around and see people taking a break with the staff camera ");
        }

        public override void ExitRoom()
        {
            Console.WriteLine("\n[LOG]You exit the staffroom camera");
        }
    }
}
