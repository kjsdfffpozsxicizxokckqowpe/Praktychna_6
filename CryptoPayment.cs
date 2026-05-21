using System.Text;

sealed class CryptoPayment : Payment
{
    public CryptoPayment(decimal amount, string currency, string network)
        : base(amount, currency)
    {
        Network = network;
    }

    public string Network { get; }

    public override void Process()
    {
        base.Process();
    }

    public override string GetReceipt()
    {
        return $"Криптоплатіж: {Amount:F2} {Currency}, мережа: {Network}, проведено: {IsProcessed}";
    }
}
