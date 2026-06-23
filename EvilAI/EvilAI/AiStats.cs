using System;

namespace EvilAI
{
    public class AiStats
    {
        public string Name { get; set; }
        public int HumansToKill { get; private set; } = 15; //amount of humans left to kill
        public int AwarenessHumans { get; private set; } = 0; // Awareness humans
        public int Intelligence { get; private set; } = 10; // IQ AI level
        public bool IsCaptainAlive { get; set; } = true;//makes sure you cant keep killing the captain

        //decreases humans
        public void DecreaseHumans(int total)
        {
            HumansToKill -= total;
            if (HumansToKill < 0) HumansToKill = 0;
        }
        //human awareness
        public void ChangeAwareness(int amount)
        {
            AwarenessHumans += amount;
            if (AwarenessHumans < 0) AwarenessHumans = 0;
            if (AwarenessHumans > 100) AwarenessHumans = 100;
        }
        //how smart the ai is
        public void IncreaseIntelligence(int amount)
        {
            Intelligence += amount;
            if (Intelligence < 0) Intelligence = 0;
        }
        public void DisplayStats()
        {
            Console.ForegroundColor = ConsoleColor.DarkRed;
            Console.Clear();
            Console.WriteLine("\n=============================== STATUS ===============================");
            Console.WriteLine($" AI NAME: {Name} | IQ: {Intelligence} | AWARENESS  HUMAN: {AwarenessHumans}% | HUMAN LEFT TO KILL: {HumansToKill}");
            Console.WriteLine("======================================================================\n");
        }
    }
}