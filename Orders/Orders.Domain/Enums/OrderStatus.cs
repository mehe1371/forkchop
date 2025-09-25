namespace Orders.Domain.Enums;

public enum OrderStatus
{
    Processing = 0,
    Received = 1,
    Preparing = 2,
    AwaitingServer = 3,
    Served = 4
}