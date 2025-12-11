class Poisoned : Effect
{
    public Poisoned(string name, int duration, int currentDuration) : base(name, duration, currentDuration) { }

    public override void Activate(Entity owner)
    {
        if (CurrentDuration > 0)
        {
            int totalDamage = CurrentDuration;

            owner.TakeDamage(totalDamage);
            Console.WriteLine($"{owner.Name} took {totalDamage} damage from the poison");

            CurrentDuration--;
        }
    }
}
