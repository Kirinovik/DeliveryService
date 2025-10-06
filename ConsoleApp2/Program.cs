class Program
{
    static void Main(string[] args)
    {
        var deliveryService = new DeliveryService();

        // Добавляем курьеров
        deliveryService.AddCourier(new Courier(1, "Ваня Сипкин", "+1234567890"));
        deliveryService.AddCourier(new Courier(2, "Олёша Леша", "+0987654321"));
        deliveryService.AddCourier(new Courier(3, "Дима Лещь", "+1122334455"));

        // Создаем заказы
        deliveryService.CreateOrder(new Order("ORD001", "Улица Пушкина дом Колотушника", "Алиса Алисовна", 150.50m));
        deliveryService.CreateOrder(new Order("ORD002", "Улица Хорошая дом 6", "Шарль Леклер", 75.25m));
        deliveryService.CreateOrder(new Order("ORD003", "Улица улица дом 93", "Жора Крыша", 200.00m));

        // Демонстрация работы с заказами
        try
        {
            deliveryService.AssignOrderToCourier("ORD001", 1);
            deliveryService.AssignOrderToCourier("ORD002", 1);
            deliveryService.AssignOrderToCourier("ORD003", 2);
        }
        catch (CourierNotAvailableException ex)
        {
            Console.WriteLine($"Ошибка курьера: {ex.Message}");
        }
        catch (OrderLimitExceededException ex)
        {
            Console.WriteLine($"Ошибка лимитов заказов: {ex.Message}");
        }

        // Отображаем информацию
        deliveryService.DisplayAllOrders();
        deliveryService.DisplayAvailableCouriers();

        // Демонстрация отслеживания через интерфейс
        Console.WriteLine("\nОтслеживание информации");
        foreach (var order in deliveryService.Orders)
        {
            var trackable = (ITrackable)order;
            Console.WriteLine(trackable.GetTrackingInfo());
        }

        // Сохраняем заказы
        deliveryService.SaveOrdersToFile();

        // Завершаем заказ
        deliveryService.CompleteOrder("ORD001");
        deliveryService.DisplayAvailableCouriers();
    }
}