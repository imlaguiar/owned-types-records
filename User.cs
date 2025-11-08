namespace owned_types_records;

public record User
{
    public Guid Id { get; init; }
    public string Name { get; init; }
    public Account Account { get; init; }

    private User(string name, Account account)
    {
        Id = Guid.NewGuid();
        Name = name;
        Account = account;
    }

    public static User Create(CreateUserWithActiveAccountParams createParams)
    {
        var address = Address.Create(
            createParams.CityName,
            createParams.StateName,
            createParams.CountryName);

        var account = Account.CreateActive(createParams.AccountNumber, address);

        return new(createParams.UserName, account);
    }
}

public record CreateUserWithActiveAccountParams(
    string UserName,
    string AccountNumber,
    string CityName,
    string StateName,
    string CountryName);