using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Game
{
    internal class Player
    {
        public string name { get; set; }
        public int hp { get; set; }
        public int strength { get; set; }

        public Player(string name)
        {
            this.name = name;
            hp = 10;
            strength = 100;
        }
        public virtual void Attack(Player Enemy)
        {
            Console.WriteLine("Take that!");
            Enemy.hp -= 1;
        }

    }
}
