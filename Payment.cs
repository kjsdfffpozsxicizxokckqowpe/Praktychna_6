using System.Text;

abstract class Payment
{
    protected Payment(decimal amount, string currency)
    {
        Amount = amount;
        Currency = currency;
    }

    public decimal Amount { get; }
    public string Currency { get; }
    public bool IsProcessed { get; private set; }

    public virtual void Process()
    {
        IsProcessed = true;
    }

    public abstract string GetReceipt();
}

