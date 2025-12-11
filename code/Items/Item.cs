class Item
{
    public string Name { get; protected set; }

    public int Amount { get; protected set; }

    public Effect Effect { get; protected set; }

    public Item(string name, int amount, Effect effect)
    {
        Name = name;
        Amount = amount;
        Effect = effect;
    }

    public virtual string Use(Entity source, Entity target)
    {

        return "";
    }
    public void setAmount(int amount)
    {
        Amount = amount;
    }
    public void reduceAmount()
    {
        Amount--;
    }
    public void addAmount(int amount)
    {
        Amount += amount;
    }
}