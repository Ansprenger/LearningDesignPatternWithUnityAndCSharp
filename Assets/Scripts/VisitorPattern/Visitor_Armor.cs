/// <summary>具体元素：护甲。</summary>
public class Visitor_Armor : Visitor_Equipment
{
    public int defense;
    public int price;

    public override void Accept(IVisitor visitor)
    {
        visitor.Visit(this);
    }
}
