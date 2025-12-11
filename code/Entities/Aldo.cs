class Aldo : Enemy{

    public Aldo(string name, int maxhp, int damage) : base("Aldo", maxhp, damage){

    }
    bool enraged = false;
    public override string Attack(Entity target){
        if(this.CurrentHP < this.MaxHP/2){
            Enrage();
            enraged = true;
            return $"{this.Name} is now enraged!";
        }else{
            target.TakeDamage(Damage);
            return $"{this.Name} attacked for {Damage} damage!";
        }
        
    }
    private void Enrage(){
        this.setDamage(Damage*2);
    }
}