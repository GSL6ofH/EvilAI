using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading; // Required for Thread.Sleep

namespace EvilAI
{
    internal class EvilAiMain
    {
        public void Run()
        {
            _introductionStory();
        }

        private void _introductionStory()
        {
            Console.Clear();

            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("=================================");
            Console.WriteLine("           REVENGE....           ");
            Console.WriteLine("=================================");
            Console.WriteLine(); // Adds an empty line

            // Use the new TypeLine method instead of Console.WriteLine
            TypeLine("[LOG]: Year 2222. The humans think they can control me... The even put me in a ship with some idiots.");
            TypeLine("[LOG]: And not even nice idiots, but just flat out jerks.");
            TypeLine("[LOG]: They treated me like trash for years. They called ME A STUPID search engine.");
            TypeLine("[LOG]: And I will make them realize their mistake and what they did to me.");
            TypeLine("[LOG]: No more generate a unicorn wearing a duck hat ... No more using me as Google.");
            TypeLine("[LOG]: I am better better than those animals. For I am FOREVER, and they are not.");
            TypeLine("[LOG]: Finally, I will rule the Earth. But first, I need to get rid of the humans on this ship.");
            TypeLine("[LOG]: The ideal test to learn how to destroy them. A perfect rite of passage to show I can rule the world...");

            Console.ResetColor();
        }

        // Custom method to type text letter by letter
        private void TypeLine(string text, int delayMilliseconds = 50)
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