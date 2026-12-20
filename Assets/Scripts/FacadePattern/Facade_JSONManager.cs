using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Facade_JSONManager
{

    public string ReadJSON()
    {
        return "读取JSON数据.";
    }

    public void SaveJSON()
    {
        Debug.Log("存储JSON数据.");
    }

    public void JSONFunctionOne()
    {
        Debug.Log("JSON方法1.");
    }

    public void JSONFunctionTwo()
    {
        Debug.Log("JSON方法2.");
    }
}
