using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Facade_ManipulateText
{
    public static string ReadText()
    {
        return "读取文本数据.";
    }

    public static void SaveText()
    {
        Debug.Log("保存文本数据.");
    }
}
