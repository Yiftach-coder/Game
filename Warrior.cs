using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Game
{
    internal class Warrior:Player
    {
        public bool HasSword
        {
            get; set;
        }
        public bool hasShield
        {
            get; private set;
        }
        public Warrior(string name) : base(name)
        {
            hasShield = true;
            HasSword = true;
        }
        public override void Attack(Player Enemy)
        {
            if (HasSword)
            {
                Console.WriteLine("Get Stubbed!");
                Enemy.hp -= 3;
            }
            else
            {
                base.Attack(Enemy);
            }
        }
        public override string ToString()
        {
            
            return $"{name} has {hp} hp, {strength} strength, {(HasSword ? "a sword" : "no sword")} and {(hasShield ? "a shield" : "no shield")}.";

        }

    }
}
