using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Composite_Team : Composite_PlayerBase, Composite_ITeam
{

    private List<Composite_PlayerBase> playerList = new List<Composite_PlayerBase>();

    private Transform m_Transform;

    void Awake()
    {
        m_Transform = gameObject.GetComponent<Transform>();
    }

    public void Add(Composite_PlayerBase player)
    {
        if (player == null) return;
        if (!playerList.Contains(player))
        {
            playerList.Add(player);
            player.GetComponent<Transform>().SetParent(m_Transform);
        }
            
    }

    public void Remove(Composite_PlayerBase player)
    {
        if (playerList.Contains(player))
        {
            playerList.Remove(player);
            player.GetComponent<Transform>().SetParent(null);
        }
    }

    public override int GetHP()
    {
        int sum = 0;
        for (int i = 0; i < playerList.Count; i++)
        {
            sum += playerList[i].GetHP();
        }
        return sum;
    }
}
