public abstract class DeliveryItem
{
    public string Id { get; set; }
    public string Address { get; set; }
    public DateTime CreatedDate { get; set; }

    protected DeliveryItem(string id, string address)
    {
        Id = id;
        Address = address;
        CreatedDate = DateTime.Now;
    }

    public abstract string GetDescription();
}