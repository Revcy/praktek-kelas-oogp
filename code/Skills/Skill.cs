abstract class Skill
{
    public string Name { get; protected set; }

    public int Damage { get; protected set; }

    public Effect Effect { get; protected set; }

    public Skill(string name, int damage, Effect effect)
    {
        Name = name;
        Damage = damage;
        Effect = effect;
    }
    public abstract string Activate(Entity source, params Entity[] target);
}