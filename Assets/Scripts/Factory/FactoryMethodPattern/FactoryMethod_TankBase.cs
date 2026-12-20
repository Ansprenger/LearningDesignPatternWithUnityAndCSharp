using UnityEngine;

public class FactoryMethod_TankBase : MonoBehaviour, IPoolable
{
    private int moveSpeed;
    private int lifeValue;

    public int MoveSpeed
    {
        get { return moveSpeed; }
        set { moveSpeed = value; }
    }

    public int LifeValue
    {
        get { return lifeValue; }
        set { lifeValue = value; }
    }

    public void InitTank(int speed, int life)
    {
        this.moveSpeed = speed;
        this.lifeValue = life;
    }

    public virtual void TankMove()
    {
        Debug.Log("坦克移动");
    }

    public virtual void TankShoot()
    {
        Debug.Log("坦克射击");
    }

    public override string ToString()
    {
        return string.Format("移动速度:{0}, 生命值:{1}", this.moveSpeed, this.lifeValue);
    }

    void IPoolable.OnDespawned()
    {
        /* 回收时重置状态 */
    }

    void IPoolable.OnSpawned()
    {
        /* 取出时初始化 */
    }
}
