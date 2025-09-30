using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Game
{
    internal class Wizard:Player
    {
        private int spellpower;
        public int Spellpower
        {
            get { return spellpower; }
            set
            {
                if (value < 0 || value > 10)
                {
                    throw new ArgumentOutOfRangeException("Spellpower must be between 0 and 10.");
                }
                spellpower = value;
            } 
        }
        public void CastSpell(Player other)
        {
            Console.WriteLine("AvadaCadabraaaaaaaaaaaaaaaaaaaa");
            other.strength -= spellpower;
            spellpower--;
        }
        public Wizard(string name):base(name)
        {
            spellpower = 1;
        }
        public override void Attack(Player Enemy)
        {
            if (spellpower > 0)
            {
                Console.WriteLine("Magic!");
                CastSpell(Enemy);
            }
            else
            {
                base.Attack(Enemy);
            }
        }
        public override string ToString()
        {
            return $"{name} has {hp} hp, {strength} strength and {spellpower} spellpower.";

        }
    }
}
