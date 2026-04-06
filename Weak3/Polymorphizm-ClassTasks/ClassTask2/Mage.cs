namespace ClassTask2;

public class Mage : Character
{
    public Mage(string name, int health, int damage) : base(name, health, damage) { }

    public override void Attack(Character target)
    {
        target.Defend(Damage);
    }

    public override void Defend(int damage)
    {
        damage /= 2;
        base.Defend(damage);
    }
}
