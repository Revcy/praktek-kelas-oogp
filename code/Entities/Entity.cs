class Entity
{


    public string Name { get; private set; }
    public int MaxHP { get; private set; }
    public int CurrentHP { get; private set; }
    public int Damage { get; private set; }

    public List<Effect> effectList = new List<Effect>
    {
    };

    public Entity(string name, int maxhp, int damage)
    {
        Name = name;
        MaxHP = maxhp;
        CurrentHP = maxhp;
        Damage = damage;
    }

    public void TakeDamage(int damage)
    {
        CurrentHP = Math.Clamp(CurrentHP - damage, 0, MaxHP);
    }

    public virtual string Attack(Entity target)
    {
        target.TakeDamage(Damage);
        return $"{this.Name} attacked {target.Name} for {Damage} damage!";
    }

    public virtual void Heal(Entity target, int healAmount)
    {
        target.CurrentHP = Math.Clamp(target.CurrentHP + healAmount, 0, target.MaxHP);
        //Console.WriteLine($"{this.Name} healed for {healAmount} HP");
    }

    public void AddEffect(Effect effect)
    {
        Effect existingEffect = effectList.Find((x) => x.Name.Equals(effect.Name));

        if (existingEffect != null)
        {
            existingEffect.addDuration(effect.Duration);
        }
        else
        {
            effectList.Add(effect);
        }
    }

    public void RemoveEffect(Effect effect)
    {
        effectList.Remove(effect);
    }

    public void CheckEffect()
    {
        CheckEffect(this);
    }

    public void CheckEffect(Entity owner)
    {
        foreach (Effect ef in owner.effectList)
        {

            ef.Activate(owner);

            if (ef.CurrentDuration <= 0)
            {
                RemoveEffect(ef);
            }
        }
    }

    public void setDamage(int newDamage)
    {
        Damage = newDamage;
    }

    public void setMaxHP(int newHP)
    {
        int temp = newHP - MaxHP;
        MaxHP = newHP;
        CurrentHP += temp;
    }
}