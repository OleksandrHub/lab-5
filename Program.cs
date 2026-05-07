using System;
using System.Collections.Generic;

public class TaskManager
{
    private static TaskManager _instance;
    private static readonly object _lock = new object();
    private List<string> _tasks = new List<string>();

    private TaskManager() { }

    public static TaskManager Instance
    {
        get
        {
            lock (_lock)
            {
                if (_instance == null)
                {
                    _instance = new TaskManager();
                }
                return _instance;
            }
        }
    }

    public void AddTask(string task)
    {
        _tasks.Add(task);
        Console.WriteLine($"[TaskManager] Завдання додано: {task}");
    }

    public void ShowTasks()
    {
        Console.WriteLine("[TaskManager] Поточний список завдань:");
        if (_tasks.Count == 0)
        {
            Console.WriteLine("  (список порожній)");
            return;
        }
        for (int i = 0; i < _tasks.Count; i++)
        {
            Console.WriteLine($"  {i + 1}. {_tasks[i]}");
        }
    }
}

public interface IPaymentProcessor
{
    void ProcessPayment(double amount, string currency);
}

public class PayPalApi
{
    public void SendPayment(double usdAmount)
    {
        Console.WriteLine($"[PayPal API] Виконано платіж на суму {usdAmount:F2} USD через PayPal.");
    }
}

public class StripeApi
{
    public void ChargeCard(double amountInCents, string cur)
    {
        Console.WriteLine($"[Stripe API] Виконано платіж на суму {amountInCents / 100.0:F2} {cur} через Stripe.");
    }
}

public class PayPalAdapter : IPaymentProcessor
{
    private readonly PayPalApi _payPal = new PayPalApi();

    public void ProcessPayment(double amount, string currency)
    {
        // Спрощена конвертація: вважаємо USD напряму
        _payPal.SendPayment(amount);
    }
}

public class StripeAdapter : IPaymentProcessor
{
    private readonly StripeApi _stripe = new StripeApi();

    public void ProcessPayment(double amount, string currency)
    {
        _stripe.ChargeCard(amount * 100, currency);
    }
}

public class PaymentService
{
    private IPaymentProcessor _processor;

    public void SetProcessor(IPaymentProcessor processor)
    {
        _processor = processor;
    }

    public void Pay(double amount, string currency = "USD")
    {
        _processor.ProcessPayment(amount, currency);
    }
}

public interface IFitnessObserver
{
    void OnActivityChanged(string metric, double value);
}

public class FitnessTracker
{
    private readonly List<IFitnessObserver> _subscribers = new List<IFitnessObserver>();
    private double _activityLevel;
    private double _heartRate;

    public void Subscribe(IFitnessObserver observer)
    {
        _subscribers.Add(observer);
        Console.WriteLine($"[FitnessTracker] Підписника додано: {observer.GetType().Name}");
    }

    public void Unsubscribe(IFitnessObserver observer)
    {
        _subscribers.Remove(observer);
        Console.WriteLine($"[FitnessTracker] Підписника видалено: {observer.GetType().Name}");
    }

    public double ActivityLevel
    {
        set
        {
            _activityLevel = value;
            Notify("Рівень активності", _activityLevel);
        }
    }

    public double HeartRate
    {
        set
        {
            _heartRate = value;
            Notify("Пульс", _heartRate);
        }
    }

    private void Notify(string metric, double value)
    {
        foreach (var obs in _subscribers)
        {
            obs.OnActivityChanged(metric, value);
        }
    }
}

public class MobileAppDisplay : IFitnessObserver
{
    private readonly string _userName;

    public MobileAppDisplay(string userName) => _userName = userName;

    public void OnActivityChanged(string metric, double value)
    {
        Console.WriteLine($"[MobileApp | {_userName}] {metric} оновлено: {value}");
    }
}

public class SmartWatchDisplay : IFitnessObserver
{
    public void OnActivityChanged(string metric, double value)
    {
        Console.WriteLine($"[SmartWatch] {metric}: {value} — вібраційне сповіщення надіслано.");
    }
}

public class HealthCoachAlert : IFitnessObserver
{
    private readonly double _threshold;

    public HealthCoachAlert(double threshold) => _threshold = threshold;

    public void OnActivityChanged(string metric, double value)
    {
        if (value > _threshold)
        {
            Console.WriteLine($"[HealthCoach] УВАГА! {metric} перевищує норму ({value} > {_threshold}).");
        }
    }
}

public abstract class Beverage
{
    public abstract string Description { get; }
    public abstract double Cost { get; }
}

public class Espresso : Beverage
{
    public override string Description => "Еспресо";
    public override double Cost => 35.0;
}

public class Tea : Beverage
{
    public override string Description => "Чай";
    public override double Cost => 25.0;
}

public abstract class BeverageDecorator : Beverage
{
    protected readonly Beverage _beverage;

    protected BeverageDecorator(Beverage beverage) => _beverage = beverage;
}

public class MilkDecorator : BeverageDecorator
{
    public MilkDecorator(Beverage beverage) : base(beverage) { }

    public override string Description => $"{_beverage.Description} + молоко";
    public override double Cost => _beverage.Cost + 8.0;
}

public class SugarDecorator : BeverageDecorator
{
    public SugarDecorator(Beverage beverage) : base(beverage) { }

    public override string Description => $"{_beverage.Description} + цукор";
    public override double Cost => _beverage.Cost + 3.0;
}

public class SyrupDecorator : BeverageDecorator
{
    private readonly string _flavor;

    public SyrupDecorator(Beverage beverage, string flavor) : base(beverage)
    {
        _flavor = flavor;
    }

    public override string Description => $"{_beverage.Description} + сироп ({_flavor})";
    public override double Cost => _beverage.Cost + 12.0;
}

class Program
{
    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        Console.WriteLine("========================================");
        Console.WriteLine(" ПАТЕРН 1: SINGLETON (TaskManager)");
        Console.WriteLine("========================================");

        TaskManager tm1 = TaskManager.Instance;
        TaskManager tm2 = TaskManager.Instance;

        tm1.AddTask("Розробити UI для головної сторінки");
        tm1.AddTask("Написати unit-тести для API");
        tm2.AddTask("Оновити документацію");

        tm1.ShowTasks();

        Console.WriteLine($"\nОдин і той самий екземпляр: {ReferenceEquals(tm1, tm2)}");

        Console.WriteLine("\n========================================");
        Console.WriteLine(" ПАТЕРН 2: ADAPTER (PaymentAdapter)");
        Console.WriteLine("========================================");

        PaymentService service = new PaymentService();

        Console.WriteLine("\n-- Оплата через PayPal --");
        service.SetProcessor(new PayPalAdapter());
        service.Pay(49.99, "USD");

        Console.WriteLine("\n-- Оплата через Stripe --");
        service.SetProcessor(new StripeAdapter());
        service.Pay(120.50, "EUR");

        Console.WriteLine("\n========================================");
        Console.WriteLine(" ПАТЕРН 3: OBSERVER (FitnessTracker)");
        Console.WriteLine("========================================");

        FitnessTracker tracker = new FitnessTracker();

        MobileAppDisplay aliceApp = new MobileAppDisplay("Alice");
        SmartWatchDisplay watch = new SmartWatchDisplay();
        HealthCoachAlert coach = new HealthCoachAlert(threshold: 85.0);

        tracker.Subscribe(aliceApp);
        tracker.Subscribe(watch);
        tracker.Subscribe(coach);

        Console.WriteLine("\n-- Зміна рівня активності --");
        tracker.ActivityLevel = 72.5;

        Console.WriteLine("\n-- Зміна пульсу (вище норми) --");
        tracker.HeartRate = 92.0;

        Console.WriteLine("\n-- Відписуємо SmartWatch --");
        tracker.Unsubscribe(watch);

        Console.WriteLine("\n-- Нова зміна рівня активності --");
        tracker.ActivityLevel = 60.0;

        Console.WriteLine("\n========================================");
        Console.WriteLine(" ПАТЕРН 4: DECORATOR (Beverage)");
        Console.WriteLine("========================================");

        Beverage drink1 = new Espresso();
        Console.WriteLine($"-- {drink1.Description}: {drink1.Cost:F2} грн");

        Beverage drink2 = new MilkDecorator(new Espresso());
        Console.WriteLine($"-- {drink2.Description}: {drink2.Cost:F2} грн");

        Beverage drink3 = new SugarDecorator(new MilkDecorator(new Espresso()));
        Console.WriteLine($"-- {drink3.Description}: {drink3.Cost:F2} грн");

        Beverage drink4 = new SyrupDecorator(new SugarDecorator(new Tea()), "карамель");
        Console.WriteLine($"-- {drink4.Description}: {drink4.Cost:F2} грн");

        Console.WriteLine("\n========================================");
        Console.WriteLine(" Виконання завершено.");
        Console.WriteLine("========================================");
    }
}