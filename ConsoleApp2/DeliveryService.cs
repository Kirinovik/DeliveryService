using System.Text.Json;

public class DeliveryService
{
    public List<Order> Orders { get; private set; }
    public Dictionary<int, Courier> Couriers { get; private set; }
    private readonly string _dataFilePath = "orders.json";

    public DeliveryService()
    {
        Orders = new List<Order>();
        Couriers = new Dictionary<int, Courier>();
    }

    public void AddCourier(Courier courier)
    {
        Couriers[courier.Id] = courier;
    }

    public void CreateOrder(Order order)
    {
        Orders.Add(order);
        Console.WriteLine($"Created: {order.GetDescription()}");
    }

    public void AssignOrderToCourier(string orderId, int courierId)
    {
        var order = Orders.FirstOrDefault(o => o.Id == orderId);
        if (order == null)
            throw new ArgumentException($"Заказ {orderId}не найден");

        if (!Couriers.TryGetValue(courierId, out var courier))
            throw new ArgumentException($"Курьер {courierId} не найден");

        if (!courier.IsAvailable)
            throw new CourierNotAvailableException($"Курьер {courier.Name} не доступен");

        if (courier.ActiveOrdersCount >= 5)
            throw new OrderLimitExceededException($"Курьер {courier.Name} достигнул лимит заказа");

        order.CourierId = courierId;
        order.Status = DeliveryStatus.Assigned;
        courier.AssignOrder();

        Console.WriteLine($"Назначенный заказ {orderId} для курьера {courier.Name}");
    }

    public void CompleteOrder(string orderId)
    {
        var order = Orders.FirstOrDefault(o => o.Id == orderId);
        if (order == null || !order.CourierId.HasValue)
            return;

        if (Couriers.TryGetValue(order.CourierId.Value, out var courier))
        {
            courier.CompleteOrder();
        }

        order.Status = DeliveryStatus.Delivered;
        Console.WriteLine($"Выполненый заказ {orderId}");
    }

    public void DisplayAllOrders()
    {
        Console.WriteLine("\nВсе заказы");
        foreach (var order in Orders)
        {
            var courierInfo = order.CourierId.HasValue ?
                Couriers[order.CourierId.Value].Name : "Не назначен";
            Console.WriteLine($"{order.Id}: {order.CustomerName} - {order.Address} | {order.Status} | Courier: {courierInfo}");
        }
    }

    public void DisplayAvailableCouriers()
    {
        Console.WriteLine("\nДоступные курьеры");
        foreach (var courier in Couriers.Values.Where(c => c.IsAvailable))
        {
            Console.WriteLine($"{courier.Id}: {courier.Name} | Активные заказы: {courier.ActiveOrdersCount}");
        }
    }

    public void SaveOrdersToFile()
    {
        try
        {
            var options = new JsonSerializerOptions { WriteIndented = true };
            string json = JsonSerializer.Serialize(Orders, options);
            File.WriteAllText(_dataFilePath, json);
            Console.WriteLine($"Заказ сохранен {_dataFilePath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Ошибка сохранения заказа: {ex.Message}");
        }
    }

    public void LoadOrdersFromFile()
    {
        try
        {
            if (File.Exists(_dataFilePath))
            {
                string json = File.ReadAllText(_dataFilePath);
                var loadedOrders = JsonSerializer.Deserialize<List<Order>>(json);
                Orders.Clear();
                Orders.AddRange(loadedOrders);
                Console.WriteLine($"Заказ загружен {_dataFilePath}");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Ошибка загрузки заказа: {ex.Message}");
        }
    }
}