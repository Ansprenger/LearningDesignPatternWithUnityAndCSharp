using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Builder_MonsterBuilder : Builder_Builder
{

    private Builder_Monster monster;

    public Builder_MonsterBuilder(int id, string name, int value)
    {
        monster = GameObject.Instantiate<GameObject>(Resources.Load<GameObject>("Builder/Builder_Monster")).GetComponent<Builder_Monster>();
        monster.InitMonster(id, name, value);
    }

    public override void BuildAudios()
    {
        Builder_AudioManager.Instance().SetAudios(monster);
    }

    public override void BuildEffects()
    {
        Builder_EffectManager.Instance().SetEffects(monster);
    }

    public override void BuildBloodBar()
    {
        Builder_BloodBarManager.Instance().SetBloodBar(monster);
    }


    public override GameObject GetResult()
    {
        return monster.gameObject;
    }
}
