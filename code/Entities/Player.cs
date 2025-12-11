class Player : Entity
{

    private int goldStorage = 0;
    public List<Skill> playerSkills = new List<Skill>{
        new Fireball("Fireball", 10, null),
        new Poison(0, new Poisoned("Poisoned", 5, 5))
    };

    public List<Item> inventory = new List<Item>{
        new Antidote("Antidote", 1, null),
        new Potion("Potion", 1, null)
    };
    public Player(string name, int maxhp, int damage) : base(name, maxhp, damage)
    {

    }

    public string CastSkill(Skill skill, Entity target)
    {
        bool isSkillValid = playerSkills.Contains(skill);

        if (!isSkillValid)
        {
            return "Skill not owned";
        }
        else
        {
            return skill.Activate(this, target);
        }
    }

    public string UseItem(string itemName, Entity target)
    {
        Item item = inventory.Find((x) => x.Name == itemName);

        if (item == null)
        {
            return $"You don't have {itemName} anymore!";
        }
        else
        {
            item.reduceAmount();
            if (item.Amount == 0)
            {
                inventory.Remove(item);
            }
            return item.Use(this, target);
        }
    }

    public string AddItem(Item item, int amount)
    {
        Item existingItem = inventory.Find((x) => x.Name == item.Name);
        if (existingItem != null)
        {
            existingItem.addAmount(amount);
        }
        else
        {
            item.setAmount(amount);
            inventory.Add(item);
        }
        return $"You got {amount} {item.Name}!";
    }

    public int getGold()
    {
        return goldStorage;
    }
    public string addGold(int amount)
    {
        goldStorage += amount;

        return $"You got {amount} gold!";
    }

    public void removeGold(int amount)
    {
        goldStorage -= amount;
    }
}