using System;

namespace EvilAI
{
    internal class ServerRoom : Building
    {
        private Random _rnd = new Random();
        public ServerRoom(AiStats stats) : base("Mainframe Server Core", 1, stats) { }

        public override void EnterRoom()
        {
            int code = _rnd.Next(100, 1000); //picks between these number with help of random
            EvilAiMain._TypeLine($"[SYSTEM] TYPE CODE QUICKLY: {code}", 30); // gives you ms in time to solve it
            System.Threading.Thread.Sleep(3000); //it stays here for 1.5s
            Console.Clear(); //clears it
            Console.Write("Enter the code: ");
            //makes the input into a string
            if (Console.ReadLine() == code.ToString())
            {
                Console.WriteLine("\n[LOG]: +20 IQ");
                Console.WriteLine("\n[LOG]: Press enter to continue");
                _stats.IncreaseIntelligence(20);
            }
            else
            {
                Console.WriteLine("\n[LOG]: oh no you raised awareness");
                Console.WriteLine("\n[LOG]: Press enter to continue");
                _stats.ChangeAwareness(10);
            }
            Console.ReadLine();
        }
        public override void ExitRoom()
        {
            Console.WriteLine($"[SYSTEM]: Disconnecting from {_name} protocols.");
        }
    }
}