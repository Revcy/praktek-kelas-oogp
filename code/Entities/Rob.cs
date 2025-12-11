class Rob : Enemy{

    public Rob(string name, int maxhp, int damage) : base("Rob", maxhp, damage){

    }
    bool charged = false;
    public override string Attack(Entity target){
        if(charged){
            target.TakeDamage(Damage*3);
            return $"{this.Name} attacked for {Damage*3} damage!";
        }else{
            charged = true;
            return $"{this.Name} is charging a big attack!";
        }
        
    }
}