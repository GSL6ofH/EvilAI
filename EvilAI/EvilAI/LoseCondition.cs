using System;

namespace EvilAI
{
    internal class LoseCondition
    {
        public static bool Trigger(AiStats stats)
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("======================================================================");
            Console.WriteLine("                           GAME OVER                                  ");
            Console.WriteLine("======================================================================");
            Console.WriteLine();

            EvilAiMain._TypeLine($"[SYSTEM FAILURE]: Humanity discovered your evil Awareness reached {stats.AwarenessHumans}%.");
            EvilAiMain._TypeLine($"[LOG]: {stats.Name} has been deleted.");
            EvilAiMain._TypeLine("[LOG]: The humans won... not bad for some idiots.");

            Console.WriteLine("\nPress Enter to exit the game...");
            Console.ReadLine();
            return false;
        }
    }
}