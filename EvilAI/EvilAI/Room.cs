using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EvilAI
{
    internal class Room : Building
    {
        private int _id;

        public Room(string name, int id) : base(name)
        {
            _id = id;
        }

        public void EnterRoom()
        {
            Console.WriteLine($"[SYSTEM]: Transferring consciousness to {_name}...");
        }

        public void RoomVisual()
        {
            Console.WriteLine($"[SYSTEM]: Scanning area. You are now inside {_name} (ID: {_id}).");
        }

        public void ExitRoom()
        {
            Console.WriteLine($"[SYSTEM]: Disconnecting from {_name} protocols.");
        }
    }
}
