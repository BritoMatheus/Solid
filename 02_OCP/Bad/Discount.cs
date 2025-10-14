namespace Solid.OCP.Bad;

public enum EProductType
{
    Eletronics = 1,
    Health = 2,
    Beauty = 3,
    Fashoin = 4

}

public class Discount
{
    public decimal Calculate(EProductType type, decimal price)
    {
        if (type == EProductType.Eletronics)
            return price * 0.9M;

        if (type == EProductType.Health)
            return price * 0.8M;

        if (type == EProductType.Beauty)
            return price * 0.75M;

        if (type == EProductType.Fashoin)
            return price * 0.7M;

        return price;
    }
}