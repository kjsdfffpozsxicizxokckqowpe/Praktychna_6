using System.Text;

sealed class CashPayment : Payment
{
    public CashPayment(decimal amount, string currency, string cashDesk)
        : base(amount, currency)
    {
        CashDesk = cashDesk;
    }

    public string CashDesk { get; }

    public override string GetReceipt()
    {
        return $"Готівковий платіж: {Amount:F2} {Currency}, каса: {CashDesk}, проведено: {IsProcessed}";
    }
}

