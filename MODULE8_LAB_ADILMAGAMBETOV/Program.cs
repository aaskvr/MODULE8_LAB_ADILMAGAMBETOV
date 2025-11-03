using System;


public interface IBeverage
{
    double GetCost();
    string GetDescription();
}

public class Coffee : IBeverage
{
    public double GetCost() { return 50.0; }
    public string GetDescription() { return "Coffee"; }
}

public class BaseBeverage : IBeverage
{
    public double GetCost() { return 40.0; }
    public string GetDescription() { return "Base Beverage"; }
}

public class BeverageDecorator : IBeverage
{
    protected IBeverage beverage;
    public BeverageDecorator(IBeverage beverage) { this.beverage = beverage; }

    public virtual double GetCost() { return beverage.GetCost(); }
    public virtual string GetDescription() { return beverage.GetDescription(); }
}

public class MilkDecorator : BeverageDecorator
{
    public MilkDecorator(IBeverage beverage) : base(beverage) { }

    public new double GetCost() { return beverage.GetCost() + 10.0; }
    public new string GetDescription() { return beverage.GetDescription() + ", Milk"; }
}

public class SugarDecorator : BeverageDecorator
{
    public SugarDecorator(IBeverage beverage) : base(beverage) { }

    public new double GetCost() { return beverage.GetCost() + 5.0; }
    public new string GetDescription() { return beverage.GetDescription() + ", Sugar"; }
}

public class ChocolateDecorator : BeverageDecorator
{
    public ChocolateDecorator(IBeverage beverage) : base(beverage) { }

    public new double GetCost() { return beverage.GetCost() + 15.0; }
    public new string GetDescription() { return beverage.GetDescription() + ", Chocolate"; }
}

public class VanillaDecorator : BeverageDecorator
{
    public VanillaDecorator(IBeverage beverage) : base(beverage) { }

    public new double GetCost() { return beverage.GetCost() + 8.0; }
    public new string GetDescription() { return beverage.GetDescription() + ", Vanilla"; }
}

public class CinnamonDecorator : BeverageDecorator
{
    public CinnamonDecorator(IBeverage beverage) : base(beverage) { }

    public new double GetCost() { return beverage.GetCost() + 6.0; }
    public new string GetDescription() { return beverage.GetDescription() + ", Cinnamon"; }
}


public interface IPaymentProcessor
{
    void ProcessPayment(double amount);
    void RefundPayment(double amount);
}

public class InternalPaymentProcessor : IPaymentProcessor
{
    public void ProcessPayment(double amount)
    {
        Console.WriteLine($"[Internal] Processing payment of {amount} via internal system.");
    }

    public void RefundPayment(double amount)
    {
        Console.WriteLine($"[Internal] Refunding payment of {amount} via internal system.");
    }
}

public class ExternalPaymentSystemA
{
    public void MakePayment(double amount)
    {
        Console.WriteLine($"[System A] Making payment of {amount}.");
    }

    public void MakeRefund(double amount)
    {
        Console.WriteLine($"[System A] Making refund of {amount}.");
    }
}

public class ExternalPaymentSystemB
{
    public void SendPayment(double amount)
    {
        Console.WriteLine($"[System B] Sending payment of {amount}.");
    }

    public void ProcessRefund(double amount)
    {
        Console.WriteLine($"[System B] Processing refund of {amount}.");
    }
}


public class PaymentAdapterA : IPaymentProcessor
{
    private ExternalPaymentSystemA externalA;
    public PaymentAdapterA(ExternalPaymentSystemA system) { externalA = system; }

    public void ProcessPayment(double amount) { externalA.MakePayment(amount); }
    public void RefundPayment(double amount) { externalA.MakeRefund(amount); }
}

public class PaymentAdapterB : IPaymentProcessor
{
    private ExternalPaymentSystemB externalB;
    public PaymentAdapterB(ExternalPaymentSystemB system) { externalB = system; }

    public void ProcessPayment(double amount) { externalB.SendPayment(amount); }
    public void RefundPayment(double amount) { externalB.ProcessRefund(amount); }
}


class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine(" Декоратор\n");

        IBeverage beverage = new Coffee();
        Console.WriteLine($"{beverage.GetDescription()} : {beverage.GetCost()} тг");

        beverage = new MilkDecorator(beverage);
        Console.WriteLine($"{beverage.GetDescription()} : {beverage.GetCost()} тг");

        beverage = new SugarDecorator(beverage);
        Console.WriteLine($"{beverage.GetDescription()} : {beverage.GetCost()} тг");

        beverage = new ChocolateDecorator(beverage);
        Console.WriteLine($"{beverage.GetDescription()} : {beverage.GetCost()} тг");

        beverage = new VanillaDecorator(beverage);
        beverage = new CinnamonDecorator(beverage);
        Console.WriteLine($"\nИтоговый заказ: {beverage.GetDescription()} : {beverage.GetCost()} тг");

        Console.WriteLine("\n Адаптер\n");

        double amount = beverage.GetCost();

        IPaymentProcessor internalProcessor = new InternalPaymentProcessor();
        internalProcessor.ProcessPayment(amount);
        internalProcessor.RefundPayment(20);

        IPaymentProcessor adapterA = new PaymentAdapterA(new ExternalPaymentSystemA());
        adapterA.ProcessPayment(amount);
        adapterA.RefundPayment(30);

        IPaymentProcessor adapterB = new PaymentAdapterB(new ExternalPaymentSystemB());
        adapterB.ProcessPayment(amount);
        adapterB.RefundPayment(40);

        Console.WriteLine("\nВсе системы успешно обработали оплату!");
    }
}
