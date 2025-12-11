class Effect
{
    public string Name { get; protected set; }
    public int Duration { get; protected set; }
    public int CurrentDuration { get; protected set; }

    public Effect(string name, int duration, int currentDuration)
    {
        this.Name = name;
        this.Duration = duration;
        this.CurrentDuration = currentDuration;
    }

    public virtual void Activate(Entity owner)
    {
    }

    public virtual void addDuration(int add){
        CurrentDuration += add;
    }
}
