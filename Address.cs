namespace owned_types_records;

public record Address
{
    public Guid Id { get; init; }
    public string City { get; init; }
    public string State { get; init; }
    public string Country { get; init; }

    private Address(string city, string state, string country)
    {
        Id = Guid.NewGuid();
        City = city;
        State = state;
        Country = country;
    }

    public static Address Create(string city, string state, string country)
    {
        return new(city, state, country);
    }
}