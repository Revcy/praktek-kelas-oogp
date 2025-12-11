class Potion : Item{

    public Potion(string name, int amount, Effect effect) : base(name, amount, effect){
    }

    public override string Use(Entity source, Entity target){
        
        target.Heal(target, 40);
        return $"{target.Name} drank the healing potion and healed for 40 HP";
    }
}