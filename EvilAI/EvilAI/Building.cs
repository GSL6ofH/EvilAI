using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EvilAI
{
    internal class Building
    {

        protected string _name;

        public Building(string name)
        {
            _name = name;
        }
        public void SayName()
        {
            Console.WriteLine(_name);
        }
    }
}

