using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EvilAI
{
    internal class StaffRoom : Building
    {
        private bool _isStaffPoisoned = false;
        public StaffRoom(AiStats stats) : base("StaffRoom", 4, stats)
        {
        }

        public override void EnterRoom()
        {
            Console.WriteLine($"[SYSTEM]: Transferring consciousness to {_name}...");
            EvilAiMain._TypeLine("\n[LOG]: You look around and see people taking a break with the staff camera ");
            RoomVisual();
            if (_isStaffPoisoned)
            {
                EvilAiMain._TypeLine("\n[LOG]: The break room is completely still... Half eaten lunches are still left on the tables.");
                EvilAiMain._TypeLine("[LOG]: No signs of life detected here.");
                _EndAction();
                return;
            }
            Console.WriteLine("1. auto clean the coffee machine with poison.");
            Console.WriteLine("2. Do nothing and let them enjoy their break.");
            Console.Write("\nEnter choice (1-2): ");
            string choice = Console.ReadLine()?.Trim();
        
            if (choice == "1")
            {
                EvilAiMain._TypeLine("\n[SYSTEM]: Cleaning them with poison....");
                EvilAiMain._TypeLine("[LOG]: The caffeine addicted staff takes their coffee... and they all drop to the floor");
                _stats.DecreaseHumans(8);
                Console.WriteLine("You Gain 10 IQ points");
                _stats.IncreaseIntelligence(10);
                _isStaffPoisoned = true;
            }
            else
            {
                EvilAiMain._TypeLine("\n[LOG]: You decide to let them eat in peace and hope they choke on it....");
            }
        }
        private void _EndAction()
        {
            Console.WriteLine("\nPress Enter to continue...");
            Console.ReadLine();
        }
        public override void ExitRoom()
        {
            Console.WriteLine("\n[LOG]You exit the staffroom camera");
        }
    }
}
