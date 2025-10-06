public class Courier
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string Phone { get; set; }
    public bool IsAvailable { get; set; }
    public int ActiveOrdersCount { get; set; }

    public Courier(int id, string name, string phone)
    {
        Id = id;
        Name = name;
        Phone = phone;
        IsAvailable = true;
        ActiveOrdersCount = 0;
    }

    public void AssignOrder()
    {
        ActiveOrdersCount++;
        if (ActiveOrdersCount >= 3)
            IsAvailable = false;
    }

    public void CompleteOrder()
    {
        ActiveOrdersCount = Math.Max(0, ActiveOrdersCount - 1);
        if (ActiveOrdersCount < 3)
            IsAvailable = true;
    }
}