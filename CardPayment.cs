using System.Text;

sealed class CardPayment : Payment
{
    public CardPayment(decimal amount, string currency, string bank)
        : base(amount, currency)
    {
        Bank = bank;
    }

    public string Bank { get; }

    public override string GetReceipt()
    {
        return $"Картковий платіж: {Amount:F2} {Currency}, банк: {Bank}, проведено: {IsProcessed}";
    }
}

