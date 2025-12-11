class Bob : Enemy{

    public Bob(string name, int maxhp, int damage) : base("Bob", maxhp, damage){

    }

    public override string Attack(Entity target){
        int healAmount = Damage/2;
        target.TakeDamage(Damage);
        Heal(this, healAmount);
        return $"{this.Name} attacked {target.Name} for {Damage} damage and healed for {healAmount} HP!";
    }
}