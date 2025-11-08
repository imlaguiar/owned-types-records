namespace owned_types_records;

public record Account
{
    public Guid Id { get; init; }
    public string Number { get; init; }
    public Address DeliveryAddress { get; init; }
    public AccountStatus Status { get; init; }

    private Account(string number, Address deliveryAddress, AccountStatus status)
    {
        Id = Guid.NewGuid();
        Number = number;
        DeliveryAddress = deliveryAddress;
        Status = status;
    }

    public static Account CreateActive(string number, Address deliveryAddress)
    {
        return new Account(number, deliveryAddress, AccountStatus.Active);
    }
}

public enum AccountStatus
{
    Active,
    Inactive,
}