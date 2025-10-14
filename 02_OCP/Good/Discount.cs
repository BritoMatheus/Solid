namespace Solid.OCP.Good;

public enum EProductType
{
    Eletronics = 1,
    Health = 2,
    Beauty = 3,
    Fashoin = 4

}

public abstract class Discount
{
    public abstract decimal Calculate(decimal price);
}

public class EletronicsDiscount : Discount
{
    public override decimal Calculate(decimal price) => price * 0.9M;
}

public class HealthDiscount : Discount
{
    public override decimal Calculate(decimal price) => price * 0.8M;
}