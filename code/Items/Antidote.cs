class Antidote : Item{

    public Antidote(string name, int amount, Effect effect) : base(name, amount, effect){
    }

    public override string Use(Entity source, Entity target){
        
        Effect existingEffect = target.effectList.Find((x) => "Poisoned" == x.Name);
        if(existingEffect != null){
            target.effectList.Remove(existingEffect);
            
            return $"{target.Name} is no longer poisoned";
        }else{
            return "The antidote didn't cleanse anything!";
        }
    }
}