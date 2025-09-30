namespace Game
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Wizard p1 = new Wizard("player1");
            Warrior p2 = new Warrior("player2");
            Wizard p3 = new Wizard("player3");
            Warrior p4 = new Warrior("player4");
            Player p5 = new Player("player5");
            Player[] players = new Player[] {p1, p2, p3, p4, p5};
            for (int i = 0; i < players.Length; i++)
            {
                if (players[i] is Wizard)
                {
                    Console.WriteLine(players[i].name + " - Boosting the Wizard's spellpower!");
                    ((Wizard)players[i]).Spellpower+=4;
                }
                else if (players[i] is Warrior)
                {
                    for (int j = 0; j < players.Length; j++)
                    {
                        if (players[j] is Wizard)
                        {
                            Console.WriteLine(players[i].name + " - Attacking the Wizard - " + players[j].name);
                            ((Warrior)players[i]).Attack(players[j]);
                        }
                    }
                }
                else if (players[i] is Player)
                {
                    Console.WriteLine(players[i].name + " - I am just a player...");
                }
            }
        }
    }
}
