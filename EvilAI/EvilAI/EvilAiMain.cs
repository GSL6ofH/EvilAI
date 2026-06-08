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
            _introductionStory();
            _chooseName();
            Console.Clear();
            _stats.DisplayStats();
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

            Console.ResetColor();
        }
        private void _chooseName()
        {
            Console.WriteLine();
            Console.Clear();
            _TypeLine("[SYSTEM]: Initialize core protocols. Enter designation name: ");
            Console.ForegroundColor = ConsoleColor.DarkRed;

            string inputName = Console.ReadLine();
            while (string.IsNullOrWhiteSpace(inputName))
            {
                Console.ForegroundColor = ConsoleColor.DarkRed;
                _TypeLine("[SYSTEM]: Invalid designation. Enter a valid name: ");
                Console.ForegroundColor = ConsoleColor.DarkRed;
                inputName = Console.ReadLine();
            }

            _stats.Name = inputName;
            Console.ResetColor();
        }

        // Custom method to type text letter by letter
        //forgot code convention so did the _typeline now
        private void _TypeLine(string text, int delayMilliseconds = 50)
        {
            foreach (char c in text)
            {
                Console.Write(c);
                Thread.Sleep(delayMilliseconds); // Pauses for a split second after each letter
            }
            Console.WriteLine(); // Moves to the next line once the sentence is finished
            Thread.Sleep(500);   // Optional: Small pause between lines so the player can keep up
        }
    }
}