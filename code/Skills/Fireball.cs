class Fireball : Skill
{
    public Fireball(string name, int damage, Effect effect) : base(name, damage, effect)
    {

    }

    //Override saat runtime
    public override string Activate(Entity source, params Entity[] targets)
    {
        int totalDamage = source.Damage + Damage;
        string report = "";
        foreach (var target in targets)
        {
            target.TakeDamage(totalDamage);
            report += $"The {Name} hit {target.Name} and dealt {totalDamage} damage\n";
        }
        return report;
    }
}