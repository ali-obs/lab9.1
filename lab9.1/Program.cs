
Payment[] payments = new Payment[]
{
    new CreditCard(250.00m),
    new Cash(75.50m),
    new MobileWallet(120.00m)
};
Array.Sort(payments);
foreach (Payment p in payments)
{
    p.Pay();
}
Console.WriteLine($"Total Paid: {Payment.TotalPaid:C}");
public interface IPayable
{
    decimal Amount { get; }
    void Pay();
}
public abstract class Payment : IPayable, IComparable<Payment>
{
    public decimal Amount { get; }
    public static decimal TotalPaid { get; protected set; } = 0;
    protected Payment(decimal amount)
    {
        Amount = amount;
    }
    public abstract void Pay();

    public int CompareTo(Payment? other)
    {
        if (other == null) return 1;
        return Amount.CompareTo(other.Amount);
    }
}
public class CreditCard : Payment
{
    public CreditCard(decimal amount) : base(amount)
    {
    }
    public override void Pay()
    {
        TotalPaid += Amount;
        Console.WriteLine($"Paid {Amount:C} via Credit Card.");
    }
}
public class Cash : Payment
{
    public Cash(decimal amount) : base(amount)
    {
    }
    public override void Pay()
    {
        TotalPaid += Amount;
        Console.WriteLine($"Paid {Amount:C} in Cash.");
    }
}
public class MobileWallet : Payment
{
    public MobileWallet(decimal amount) : base(amount)
    {
    }
    public override void Pay()
    {
        TotalPaid += Amount;
        Console.WriteLine($"Paid {Amount:C} using Mobile Wallet.");
    }
}