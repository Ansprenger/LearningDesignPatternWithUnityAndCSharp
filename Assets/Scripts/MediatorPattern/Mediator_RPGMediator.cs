public class Mediator_RPGMediator
{

    private Mediator_RPGPlayer m_RPGPlayer;
    private Mediator_RPGBoss m_RPGBoss;

    public Mediator_RPGPlayer RPGPlayer
    {
        set { m_RPGPlayer = value; }
    }

    public Mediator_RPGBoss RPGBoss
    {
        set { m_RPGBoss = value; }
    }


    public void Attack(object obj)
    {
        if (obj is Mediator_RPGPlayer)
            m_RPGBoss.Damage(m_RPGPlayer.ATK);
        else if (obj is Mediator_RPGBoss)
            m_RPGPlayer.Damage(m_RPGBoss.ATK);
    }

}
