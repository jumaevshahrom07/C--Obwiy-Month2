namespace ClassTask2;

public abstract class Character // - Personazh,  Defend - zawiwatsa Damage - uron
{
    public string Name { get; set; } = string.Empty;
    public int Health { get; set; }
    public int Damage { get; set; }

    public Character( string name, int health, int damage )
    {
        Name = name;
        Health = health;
        Damage = damage;
    }

    public abstract void Attack(Character target);

    public virtual void Defend(int damage)
    {
        Health -= damage;
    }

    public bool IsAlive()
    {
        if (Health <= 0)
        {
            return false;
        }

        else
        {
            return true;
        }
    }
}
