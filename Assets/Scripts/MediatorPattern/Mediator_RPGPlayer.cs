using UnityEngine;

public class Mediator_RPGPlayer
{

    private string name;
    private int hp;
    private int atk;

    private Mediator_RPGMediator m_RPGMediator;

    public string Name
    {
        get { return name; }
        set { name = value; }
    }

    public int HP
    {
        get { return hp; }
        set { hp = value; }
    }

    public int ATK
    {
        get { return atk; }
        set { atk = value; }
    }

    public Mediator_RPGPlayer(string name, int hp, int atk, Mediator_RPGMediator mediator)
    {
        this.name = name;
        this.hp = hp;
        this.atk = atk;
        this.m_RPGMediator = mediator;
    }

    public void Attack()
    {
        m_RPGMediator.Attack(this);
    }

    public void Damage(int value)
    {
        this.hp -= value;
        Debug.Log(this.name + "角色的生命值：" + this.hp);
    }

    public override string ToString()
    {
        return string.Format("名称:{0}, 生命值:{1}, 攻击力:{2}", this.name, this.hp, this.atk);
    }
}
