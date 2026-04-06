namespace ClassTask2;

public class Archer : Character
{
    public Archer( string name, int health, int damage ) : base( name, health, damage ){}

    public override void Attack(Character target)
    {
        Random random = new Random();
        int shance = random.Next(1, 101);

        if (shance <= 30)
        {
            target.Defend(Damage * 2);
        }

        else
        {
            target.Defend(Damage);
        }
    }
}
