using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Facade_TextDemo : MonoBehaviour {

	void Start () {
        //Demo_1();
        Demo_2();
	}

    private void Demo_1()
    {
        string xmlStr = Facade_XMLTools.GetXML();
        Debug.Log(xmlStr);

        Facade_JSONManager jsonManager = new Facade_JSONManager();
        string jsonStr = jsonManager.ReadJSON();
        Debug.Log(jsonStr);

        string textStr = Facade_ManipulateText.ReadText();
        Debug.Log(textStr);
    }

    private void Demo_2()
    {
        string xml = Facade_FacadeTools.GetXML();
        Debug.Log(xml);

        string json = Facade_FacadeTools.GetJSON();
        Debug.Log(json);

        string text = Facade_FacadeTools.GetText();
        Debug.Log(text);
    }
}
