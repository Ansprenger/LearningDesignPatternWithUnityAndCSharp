using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Builder_BossBuilder : Builder_Builder
{

    private Builder_Monster boss;

    public Builder_BossBuilder(int id, string name, int value)
    {
        boss = GameObject.Instantiate<GameObject>(Resources.Load<GameObject>("Builder/Builder_Boss")).GetComponent<Builder_Monster>();
        boss.InitMonster(id, name, value);
    }

    public override void BuildAudios()
    {
        Builder_AudioManager.Instance().SetAudios(boss);
    }

    public override void BuildEffects()
    {
        Builder_EffectManager.Instance().SetEffects(boss);
    }

    public override void BuildBloodBar()
    {
        //BloodBarManager.Instance().SetBloodBar(boss);
        boss.BloodBar = "Boss固定血条";
    }


    public override GameObject GetResult()
    {
        return boss.gameObject;
    }
}
