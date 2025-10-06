public class OrderLimitExceededException : Exception
{
    public OrderLimitExceededException(string message) : base(message) { }
}