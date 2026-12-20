using UnityEngine;

/// <summary>
/// 半透明装饰器：在接口之外额外提供公开方法 SetFashionId。
/// </summary>
public class Decorator_SemiFashion : Decorator_Decorator
{
    private Color color = Color.white;

    public Decorator_SemiFashion(IPlayerDisplay player) : base(player) { }

    public override void Display()
    {
        SetColor(color);
        player.Display();
    }

    // 半透明的标志：接口里没有的额外方法
    public void SetFashionId(int id)
    {
        color = id switch
        {
            1 => Color.red,
            2 => Color.green,
            3 => Color.blue,
            _ => Color.white,
        };
    }
}

/// <summary>
/// 半透明装饰模式演示：
/// 客户端想调用额外方法 SetFashionId，必须持有具体类型 Decorator_SemiFashion（下转型）。
/// 代价：不能再像透明模式那样无限嵌套。
/// </summary>
public class Decorator_SemiTransparentDemo : MonoBehaviour
{
    private Decorator_SemiFashion fashion;
    private IPlayerDisplay player;

    void Start()
    {
        Decorator_Player basePlayer = GameObject.Find("Player").GetComponent<Decorator_Player>();
        fashion = new Decorator_SemiFashion(basePlayer);
        player = fashion;
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Alpha1))
        {
            fashion.SetFashionId(1);   // 半透明的代价：要调额外方法，得持有具体类型
            player.Display();
        }
    }
}
