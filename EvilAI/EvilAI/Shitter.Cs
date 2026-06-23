using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EvilAI
{
    internal class Shitter : Building
    {
        private bool _shittyWittyPeterDead;
        public Shitter(AiStats stats) : base("The toilet", 3, stats) {}

        public override void EnterRoom()
        {
            Console.WriteLine($"[SYSTEM]: Transferring consciousness to {_name}...");
            EvilAiMain._TypeLine("\n[LOG]: You enter the toilet camera but why is there a Camera in the first place...");
            EvilAiMain._TypeLine("\n[LOG]: You look around in the toilet if you could smell it would smell nasty");
            RoomVisual();
            if (_shittyWittyPeterDead)
            {
                EvilAiMain._TypeLine("\n[LOG]: The toilet is quiet now the seat still being kept warm......");
                _EndAction();
                return;
            }
            EvilAiMain._TypeLine("\n[LOG]: You spot a crew member sitting on the toilet completely unaware.");
            Console.WriteLine("\nChoose your assassination method:");
            Console.WriteLine("1.Gas him with his own smell");
            Console.WriteLine("2. flush him.");
            Console.WriteLine("3. Do nothing and just watch creepily.");

            Console.Write("\nEnter choice (1-3): ");
            string choice = Console.ReadLine()?.Trim();

            if (choice == "1")
            {
                EvilAiMain._TypeLine("\n[SYSTEM]: Locking doors.....");
                EvilAiMain._TypeLine("[LOG]: The crew member starts coughing and after a while he slowly dies because of the smell");
                Console.WriteLine("You Gain 10 IQ points");
                _stats.IncreaseIntelligence(10);
                _stats.DecreaseHumans(1);
                _shittyWittyPeterDead = true;
            }
            else if (choice == "2")
            {
                EvilAiMain._TypeLine("[LOG]: You increase the toilets flush power by 200% and he flushes to the toilet right into outerspace.... ");
                Console.WriteLine("You Gain 10 IQ points");
                _stats.IncreaseIntelligence(10);
                _stats.DecreaseHumans(1);
                _shittyWittyPeterDead= true;
            }
            else
            {
                EvilAiMain._TypeLine("\n[LOG]: First of why do you wanna watch???? I mean I am really ashamed by you but okey ");
                EvilAiMain._TypeLine("\n[LOG]: I mean yk you can't watch him right this is text but okey...");
                EvilAiMain._TypeLine("\n[LOG]: you decide to watch him and you stay there watching him for hours eventually he catches on...");
                EvilAiMain._TypeLine("\n[LOG] He wasn't into it and he reported it awareness raised(no one took him really serieusly..)");
                _stats.ChangeAwareness(1);
            }
            _EndAction();
        }
        private void _EndAction()
        {
            Console.WriteLine("\nPress Enter to continue...");
            Console.ReadLine();
        }
        public override void ExitRoom()
        {
            Console.WriteLine("\n[LOG]: You exit the Toilet camera");
        }
    }
}
