using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Facade_MyDebug
{
    //开发过程中,state为true。发布的时候设为false
    private static bool state = false;

    public static void Log(object message)
    {
        if (state)
        {
            Debug.Log(message);
        }
    }

    public static void LogWarning(object message)
    {
        if(state)
        {
            Debug.LogWarning(message);
        }
    }

    public static void LogError(object message)
    {
        if (state)
        {
            Debug.LogError(message);
        }
    }
}
