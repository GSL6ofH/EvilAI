using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EvilAI
{
    internal class LivingArea : Building
    {
        private bool _isStaffPoisoned = false;
        public LivingArea(AiStats stats) : base("LivingArea", 5, stats)
        {
        }

        public override void EnterRoom()
        {
            Console.WriteLine($"[SYSTEM]: Transferring consciousness to {_name}...");
            EvilAiMain._TypeLine("\n[LOG]: you look around with the living room camera and its very empty, there are a lot of people tho so be carefull");
            RoomVisual();
            if (_isStaffPoisoned)
            {
                EvilAiMain._TypeLine("\n[LOG]: The room is quiet and laid with corps");
                EvilAiMain._TypeLine("[LOG]: No signs of life detected here.");
                _EndAction();
                return;
            }
            if (_stats.Intelligence < 90)
            {
                EvilAiMain._TypeLine("\n[WARNING]: Your IQ is too low you let the alarm go off");
                EvilAiMain._TypeLine("[SYSTEM]: You were spotted (you need 90 iq to not raise awareness)");
                _stats.ChangeAwareness(30);
                _EndAction();
                return;
            }
            else
            {
                EvilAiMain._TypeLine("you decide to kill them by turning of the gravity");
                _stats.DecreaseHumans(15);
            }
        }
        private void _EndAction()
        {
            Console.WriteLine("\nPress Enter to continue...");
            Console.ReadLine();
        }
        public override void ExitRoom()
        {
            Console.WriteLine("\n[LOG]You exit the living room camera");

        }
    }
}
