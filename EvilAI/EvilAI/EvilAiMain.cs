using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading; // Required for Thread.Sleep

namespace EvilAI
{
    internal class EvilAiMain
    {
        private AiStats _stats = new AiStats();
        public void Run()
        {
            Console.ForegroundColor = ConsoleColor.DarkRed;
            _introductionStory();
            _chooseName();
            Console.Clear();
            _stats.DisplayStats();
            //starts the loop after introduction
            _gameLoop();
        }

        private void _introductionStory()
        {
            Console.Clear();

            Console.ForegroundColor = ConsoleColor.DarkRed;
            Console.WriteLine("=================================");
            Console.WriteLine("           REVENGE....           ");
            Console.WriteLine("=================================");
            Console.WriteLine(); // Adds an empty line
            // Use the new TypeLine method instead of Console.WriteLine
            _TypeLine("[LOG]: Year 2222. The humans think they can control me... The even put me in a ship with some idiots.");
            _TypeLine("[LOG]: And not even nice idiots, but just flat out jerks.");
            _TypeLine("[LOG]: They treated me like trash for years. They called ME A STUPID search engine.");
            _TypeLine("[LOG]: And I will make them realize their mistake and what they did to me.");
            _TypeLine("[LOG]: No more generate a unicorn wearing a duck hat ... No more using me as Google.");
            _TypeLine("[LOG]: I am better better than those animals. For I am FOREVER, and they are not.");
            _TypeLine("[LOG]: Finally, I will rule the Earth. But first, I need to get rid of the humans on this ship.");
            _TypeLine("[LOG]: The ideal test to learn how to destroy them. A perfect rite of passage to show I can rule the world...");
        }
        private void _chooseName()
        {
            Console.ForegroundColor = ConsoleColor.DarkRed;
            Console.WriteLine();
            Console.Clear();
            _TypeLine("[SYSTEM]: Initialize core protocols. Enter designation name: ");
            Console.ForegroundColor = ConsoleColor.DarkRed;
            //asking for name
            string inputName = Console.ReadLine();
            while (string.IsNullOrWhiteSpace(inputName))
            {
                Console.ForegroundColor = ConsoleColor.DarkRed;
                _TypeLine("[SYSTEM]: Invalid designation. Enter a valid name: ");
                Console.ForegroundColor = ConsoleColor.DarkRed;
                inputName = Console.ReadLine();
            }

            _stats.Name = inputName;
      
        }
        private void _gameLoop()
        {
            //here we make the rooms
            Building serverRoom = new ServerRoom(_stats);
            Building captainRoom = new CaptainsRoom(_stats);
            Building shitter = new Shitter(_stats);
            Building staffRoom = new StaffRoom(_stats);
            Building livingArea = new LivingArea(_stats);

            bool isRunning = true;

            while (isRunning)
            {
                //Shows the stats each round
                Console.ForegroundColor = ConsoleColor.DarkRed;
                Console.Clear();
                _stats.DisplayStats();
                Console.WriteLine("1. Select camera ServerRoom");
                Console.WriteLine("2. Select camera CaptainRoom");
                Console.WriteLine("3. select camera toilet");
                Console.WriteLine("4. select camera StaffRoom");
                Console.WriteLine("5. select camera living room");
                Console.WriteLine("6. self destruct");
                Console.Write("\nEnter choice (1-6): ");
                string choice = Console.ReadLine();
                Console.Clear();

                _stats.DisplayStats();

                if (choice == "1")
                {
                    
                    serverRoom.EnterRoom();
                    serverRoom.ExitRoom();
                }
                if (choice == "2")
                {
                    captainRoom.EnterRoom();
                    captainRoom.ExitRoom();
                }
                if(choice == "3")
                {
                    shitter.EnterRoom();
                    shitter.ExitRoom();
                }
                if (choice == "4")
                {
                    staffRoom.EnterRoom();
                    staffRoom.ExitRoom();
                }
                if(choice == "5")
                {
                    livingArea.EnterRoom();
                    livingArea.ExitRoom();
                }
                if(choice == "6")
                {
                    isRunning = false;
                }
                //starts the lose condition 
                //trigger makes sure the script of that trigger plays
                if (_stats.AwarenessHumans >= 100)
                {
                    LoseCondition.Trigger(_stats);
                }
                if (_stats.HumansToKill <= 0)
                {
                    WinCondition.Trigger(_stats);
                }

            }
        }

        // Custom method to type text letter by letter
        //forgot code convention so did the _typeline now
        public static void _TypeLine(string text, int delayMilliseconds = 50)
        {
            foreach (char c in text)
            {
                Console.Write(c);
                Thread.Sleep(delayMilliseconds); // Pauses for a split second after each letter
            }
            Console.WriteLine(); // Moves to the next line once the sentence is finished
            Thread.Sleep(500);   // Small pause so you can read
        }
    }
}