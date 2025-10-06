public class Order : DeliveryItem, ITrackable
{
    public string CustomerName { get; set; }
    public decimal TotalAmount { get; set; }
    public DeliveryStatus Status { get; set; }
    public int? CourierId { get; set; }

    public Order(string id, string address, string customerName, decimal totalAmount)
        : base(id, address)
    {
        CustomerName = customerName;
        TotalAmount = totalAmount;
        Status = DeliveryStatus.Pending;
    }

    public override string GetDescription()
    {
        return $"Заказ {Id} для {CustomerName} на {Address}";
    }

    public string GetTrackingInfo()
    {
        return $"Заказ {Id}: {Status} - {Address}";
    }

    public DeliveryStatus GetStatus()
    {
        return Status;
    }
}