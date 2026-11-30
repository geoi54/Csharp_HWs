//4)
class GameTimer
{
    public int seconds;
    public event Action? TimeUp;

    public GameTimer(int seconds)
    {
        this.seconds = seconds;
    }

    public void Tick()
    {
        if (seconds <= 0) return;

        seconds--;
        if (seconds == 0)
        {
            TimeUp?.Invoke();
        }
    }
}

// 5)
class Weapon
{
    public Func<int, int>? DamageModifier;

    public int Attack(int baseDamage)
    {
        if (DamageModifier != null)
        {
            return DamageModifier(baseDamage);
        }
        return baseDamage;
    }
}

// 6)
class Monster
{
    public string Name;
    public int HP;
    public event Action<string>? Died;

    public Monster(string name, int hp)
    {
        Name = name;
        HP = hp;
    }

    public void TakeDamage(int damage)
    {
        if (HP <= 0) return;

        HP -= damage;
        if (HP < 0) HP = 0;

        if (HP == 0)
        {
            Died?.Invoke(Name);
        }
    }
}

class Program
{
