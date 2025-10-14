namespace Solid.LSP.Bad;

public class BankAccount
{
    public virtual void Withdraw(decimal amount)
    {
    }
}

public class SavingsAccount : BankAccount
{
    public decimal Balance { get; set; }

    public override void Withdraw(decimal amount)
    {
        if (amount > Balance)
        {
            throw new InvalidOperationException("Insufficient funds");
        }

        Balance -= amount;
    }
}