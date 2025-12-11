class Ashe : Enemy{
    private List<Effect> effects;
    public Ashe(string name, int maxhp, int damage) : base("Ashe", maxhp, damage){
        effects = new();
        effects.Add(new Poisoned("Poisoned", 2, 2));
    }

    public override string Attack(Entity target){
        target.TakeDamage(Damage);
        
        foreach(var effect in effects){
            target.AddEffect(effect);
        }

        return $"{this.Name} poisoned {target.Name} for 2 turns and attacked for {Damage} damage!";
    }
}