using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Singleton_Test : MonoBehaviour
{
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            Singleton_Mono.Instance.SingletonDebug();
            GameConfig.Instance.ShowInfo();
        }
    }
}
