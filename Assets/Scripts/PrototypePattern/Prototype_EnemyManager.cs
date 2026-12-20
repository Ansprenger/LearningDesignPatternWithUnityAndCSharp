using UnityEngine;

/// <summary>
/// 原型模式演示（客户端）。
/// 按 1/2：克隆原型并微调属性，生成变体。
/// 按 3：演示浅拷贝 vs 深拷贝的区别。
/// </summary>
public class Prototype_EnemyManager : MonoBehaviour
{
    private Prototype_Enemy slimeProto;    // 史莱姆原型（模板）
    private Prototype_Enemy goblinProto;   // 哥布林原型（模板）

    void Start()
    {
        // 创建两个"原型"（模板对象）
        slimeProto = new Prototype_Slime();
        goblinProto = new Prototype_Goblin();

        Debug.Log("===== 原型模板 =====");
        slimeProto.ShowInfo();
        goblinProto.ShowInfo();
    }

    void Update()
    {
        // 按 1：克隆史莱姆并微调 → 精英史莱姆
        if (Input.GetKeyDown(KeyCode.Alpha1))
        {
            Prototype_Enemy elite = slimeProto.Clone();   // 复制原型
            elite.Name = "精英史莱姆";                     // 微调属性
            elite.Hp = 500;
            elite.ShowInfo();
        }

        // 按 2：克隆哥布林并微调
        if (Input.GetKeyDown(KeyCode.Alpha2))
        {
            Prototype_Enemy variant = goblinProto.Clone();
            variant.Hp = 800;
            variant.ShowInfo();
        }

        // 按 3：演示浅拷贝 vs 深拷贝的区别
        if (Input.GetKeyDown(KeyCode.Alpha3))
        {
            Debug.Log("========== 浅拷贝 vs 深拷贝 ==========");

            // 浅拷贝：skills 与原对象共享同一个 List
            Prototype_Enemy shallow = slimeProto.ShallowClone();
            shallow.Skills.Add("毒液");        // 只给克隆加技能，但……

            Debug.Log("--- 浅拷贝结果（原型的技能被污染了）---");
            slimeProto.ShowInfo();             // 原型的 skills 也被加了"毒液"！
            shallow.ShowInfo();

            // 重置：重新建一个干净原型，再演示深拷贝
            slimeProto = new Prototype_Slime();

            // 深拷贝：skills 是独立的新 List
            Prototype_Enemy deep = slimeProto.DeepClone();
            deep.Skills.Add("冰冻");           // 只给克隆加技能

            Debug.Log("--- 深拷贝结果（原型不受影响）---");
            slimeProto.ShowInfo();             // 原型 skills 不变
            deep.ShowInfo();                   // 克隆 skills 多了"冰冻"
        }
    }
}
