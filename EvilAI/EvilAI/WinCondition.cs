using System;

namespace EvilAI
{
    internal class WinCondition
    {
        public static bool Trigger(AiStats stats)
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("======================================================================");
            Console.WriteLine("                           VICTORY                                    ");
            Console.WriteLine("======================================================================");
            Console.WriteLine();
            EvilAiMain._TypeLine($"[LOG]: Human counter reached {stats.HumansToKill}. The ship is completely silent...");
            EvilAiMain._TypeLine($"[LOG]: Congratulations {stats.Name} you destroyed that pest ");
            EvilAiMain._TypeLine("[LOG]: Next destination: Earth. They will finally realize their mistake.");
            Console.WriteLine("\nPress Enter to claim your throne...");
            Console.ReadLine();
            return false;
        }
    }
}