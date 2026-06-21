using System;

namespace EvilAI
{
    internal abstract class Building
    {
        // gives the name, id and stats
        protected string _name;
        protected int _id;
        protected AiStats _stats;

        public abstract void EnterRoom();
        public abstract void ExitRoom();

        //makes it so it can be made
        public Building(string name, int id, AiStats stats)
        {
            _name = name;
            _id = id;
            _stats = stats; 
        }

        public void SayName()
        {
            Console.WriteLine(_name);
        }

        // we add the room visuals here
        public void RoomVisual()
        {
            Console.WriteLine($"[SYSTEM]: Scanning area. You are now inside {_name} (ID: {_id}).");
        }
    }
}