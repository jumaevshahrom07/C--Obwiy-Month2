using ClassTask2;

List<Character> characters = new List<Character>()
{
    new Warrior("Shahrom", 100, 20),
    new Mage("Akbar", 100, 30),
    new Archer("Abdulloh", 100, 40)
};

foreach (var attacker in characters)
{
    foreach (var target in characters)
    {
        if (attacker != target && target.IsAlive())
        {
            attacker.Attack(target);
            Console.WriteLine($"{attacker.Name} ataka mekna {target.Name}");
            Console.WriteLine($"{target.Name} boqimondai health: {target.Health}");
            Console.WriteLine("==========================");

            if (target.IsAlive() == false)
            {
                Console.WriteLine($"{target.Name} murd!");
            }
        }
    }
}