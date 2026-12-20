using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Builder_Monster : MonoBehaviour {

    //定义字段/属性：id，名字，血量，音效，特效，血条；

    private int id;
    private string monsterName;
    private int lifeValue;
    private string audios;
    private string effects;
    private string bloodBar;

    public int Id
    {
        get { return id; }
        set { id = value; }
    }

    public string MonsterName
    {
        get { return monsterName; }
        set { monsterName = value; }
    }

    public int LifeValue
    {
        get { return lifeValue; }
        set { lifeValue = value; }
    }

    public string Audios
    {
        get { return audios; }
        set { audios = value; }
    }

    public string Effects
    {
        get { return effects; }
        set { effects = value; }
    }

    public string BloodBar
    {
        get { return bloodBar; }
        set { bloodBar = value; }
    }

    //定义构造方法：通过id，名字，血量完成构造；

    public void InitMonster(int id, string monsterName, int lifeValue)
    {
        this.id = id;
        this.monsterName = monsterName;
        this.lifeValue = lifeValue;
    }


    //定义行为方法：显示血条，释放特效，播放音效；

    public void ShowBloodBar()
    {
        Debug.Log("当前小怪的血条:" + bloodBar);
    }

    public void ShowEffects()
    {
        Debug.Log("释放特效:" + effects);
    }

    public void PlayAudios()
    {
        Debug.Log("播放音效:" + audios);
    }
}
