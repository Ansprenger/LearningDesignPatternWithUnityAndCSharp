using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Facade_FacadeTools
{

    public static string GetXML()
    {
        return Facade_XMLTools.GetXML();
    }

    public static string GetJSON()
    {
        Facade_JSONManager jm = new Facade_JSONManager();
        return jm.ReadJSON();
    }

    public static string GetText()
    {
        return Facade_ManipulateText.ReadText();
    }
}
