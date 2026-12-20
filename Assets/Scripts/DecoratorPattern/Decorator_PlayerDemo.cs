using UnityEngine;

/// <summary>
/// 透明装饰模式演示：
/// 客户端只认识 IPlayerDisplay 接口，可以像"套娃"一样自由嵌套、运行时随时叠加装饰器。
/// </summary>
public class Decorator_PlayerDemo : MonoBehaviour
{
    private IPlayerDisplay player;

    void Start()
    {
        // 场景里 Player 物体上挂的 Decorator_Player
        Decorator_Player basePlayer = GameObject.Find("Player").GetComponent<Decorator_Player>();

        // 透明嵌套：称号(时装(玩家)) —— 三层套娃
        player = new Decorator_Title(
                    new Decorator_Fashion(basePlayer, Color.red),
                    new Vector3(2, 2, 2));

        player.Display();   // 依次执行：改称号(大小) → 换时装(颜色) → 显示本体
    }

    void Update()
    {
        // 按空格：再套一层时装，演示"运行时动态叠加职责"
        if (Input.GetKeyDown(KeyCode.Space))
        {
            player = new Decorator_Fashion(player, Color.blue);   // 又包一层
            player.Display();
        }
    }
}
