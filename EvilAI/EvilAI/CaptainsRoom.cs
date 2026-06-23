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
            EvilAiMain._TypeLine("\n[LOG]: Watching around in the Captain Room with the camera.");
            RoomVisual();
            //makes it so it quits when he is dead
            if (!_stats.IsCaptainAlive)
            {
                EvilAiMain._TypeLine("\n[LOG]: The room is empty..... The captain's body lies coldly on the floor.....");
                EvilAiMain._TypeLine("[LOG]: Nothing left to do here....");
                _EndAction();
                return;
            }
            // checks if you have lower than
            if (_stats.Intelligence < 60)
            {
                EvilAiMain._TypeLine("\n[WARNING]: Your IQ is too low you let the alarm go off");
                EvilAiMain._TypeLine("[SYSTEM]: The captain spotted you (you need 70 iq to not raise awareness");
                _stats.ChangeAwareness(30);
                _EndAction();
                return;
            }
            // if the iq high enough you can kill him
            Console.WriteLine("The captain doesn't spot you. Do you wish to end him? (Yes / No)");
            //the ? makes sure thatit does'nt  quit with a empty input or crashes
            //trim for spaces and to lower so if someone puts in YEs it still works
            string choice = Console.ReadLine()?.Trim().ToLower();
            // if yes you kill him
            if (choice == "yes")
            {
                EvilAiMain._TypeLine("\n[LOG]: Executing termination protocol... The captain is no more.");
                _stats.DecreaseHumans(1);
                _stats.IsCaptainAlive = false;
            }
            //anything else no
            else
            {
                EvilAiMain._TypeLine("\n[LOG]: You decided to spare him for now...");
            }
            _EndAction();
        }
        //so you need to press enter
        private void _EndAction()
        {
            Console.WriteLine("\nPress Enter to continue...");
            Console.ReadLine();
        }
        public override void ExitRoom()
        {
            Console.WriteLine("\n[LOG]: You exit the CaptainsRoom Camera");
        }
    }
}
