class Poison : Skill
{
    public Poison(int damage, Effect effect) : base("Poison", damage, effect)
    {

    }

    public override string Activate(Entity source, params Entity[] target)
    {
        target[0].AddEffect(Effect);
        return $"{target[0].Name} is now poisoned for {Effect.Duration} turn";
    }
}