namespace P02___King_sGambit
{
    public class Program
    {
        static void Main()
        {
            King king = new King(Console.ReadLine());

            Dictionary<string, Soldier> army = new Dictionary<string, Soldier>();

            string[] royalGuards = Console.ReadLine().Split();
            foreach (var name in royalGuards)
            {
                RoyalGuard guard = new RoyalGuard(name);
                army.Add(name, guard);
                king.UnderAttack += guard.KingUnderAttack;
            }

            string[] footmen = Console.ReadLine().Split();
            foreach (var name in footmen)
            {
                Footman footman = new Footman(name);
                army.Add(name, footman);
                king.UnderAttack += footman.KingUnderAttack;
            }

            string input = Console.ReadLine();
            while (input != "End")
            {
                string[] tokens = input.Split();
                string command = tokens[0];

                if (command == "Attack")
                {
                    king.OnAttack();
                }
                else if (command == "Kill")
                {
                    string name = tokens[1];
                    Soldier soldier = army[name];
                    king.UnderAttack -= soldier.KingUnderAttack;
                    army.Remove(name);
                }

                input = Console.ReadLine();
            }
        }
    }
}
