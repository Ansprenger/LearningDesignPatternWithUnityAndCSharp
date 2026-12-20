using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Facade_DebugDemo : MonoBehaviour {


	void Start () {

        Facade_MyDebug.Log("普通信息.");

        Facade_MyDebug.LogWarning("警告信息.");

        Facade_MyDebug.LogError("错误信息.");
	}
	

}
