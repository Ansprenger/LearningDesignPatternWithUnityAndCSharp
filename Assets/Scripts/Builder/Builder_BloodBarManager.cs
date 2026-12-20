using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Builder_BloodBarManager
{

    private static Builder_BloodBarManager instance;
    private Builder_BloodBarManager() { }
    public static Builder_BloodBarManager Instance()
    {
        if(instance == null){
            instance = new Builder_BloodBarManager();
        }
        return instance;
    }

    public void SetBloodBar(Builder_Monster monster)
    {
        monster.BloodBar = "小怪血条" + monster.LifeValue;
    }

}
