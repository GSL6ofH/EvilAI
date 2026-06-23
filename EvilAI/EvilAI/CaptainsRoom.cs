using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EvilAI
{
    internal class CaptainsRoom : Building
    {
        public CaptainsRoom( AiStats stats) : base("CaptainsRoom",2, stats) { }
        
        public override void EnterRoom()
        {
            Console.WriteLine($"[SYSTEM]: Transferring consciousness to {_name}...");
            EvilAiMain._TypeLine("\n[LOG]:watching around in the Captain Room with the camera.");
            RoomVisual();
            if (_stats.Intelligence >= 20)
            {
                Console.WriteLine("the captains spotted that you looked at him");
            }
            if ( _stats.Intelligence<= 20)
            {
                Console.WriteLine("the captain does'nt spot you do you wish to end him");
                Console.WriteLine("Yes or no");
            }
        }

        public override void ExitRoom()
        {
            Console.WriteLine("You exit the CaptainsRoom Camera");
        }
    }
}
