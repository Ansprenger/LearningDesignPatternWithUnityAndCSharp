using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Builder_Director
{

    public void Construct(Builder_Builder builder)
    {
        builder.BuildAudios();
        builder.BuildEffects();
        builder.BuildBloodBar();
    }

}
