using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Builder_EffectManager
{

    private static Builder_EffectManager instance;
    public static Builder_EffectManager Instance()
    {
        if(instance == null)
        {
            instance = new Builder_EffectManager();
        }
        return instance;
    }

    private Dictionary<int, string> effectDic = null;

    private Builder_EffectManager()
    {
        effectDic = new Dictionary<int, string>();
        effectDic.Add(1, "effect1.prefab");
        effectDic.Add(2, "effect2.prefab");
        effectDic.Add(3, "effect3.prefab");
        effectDic.Add(4, "effect4.prefab");
    }

    public void SetEffects(Builder_Monster monster)
    {
        string tempEffect = null;
        effectDic.TryGetValue(monster.Id, out tempEffect);
        monster.Effects = tempEffect;
    }
}
