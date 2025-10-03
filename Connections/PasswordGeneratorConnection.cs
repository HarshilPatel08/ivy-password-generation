namespace IVYPasswordGenerator.Connections;

public class PasswordGeneratorConnection : IConnection
{
    public void RegisterServices(IServiceCollection services)
    {
        services.AddSingleton<IPasswordGeneratorService, PasswordGeneratorService>();
    }

    public string GetConnectionType() => typeof(PasswordGeneratorConnection).ToString();

    public string GetContext(string connectionString) => string.Empty;

    public ConnectionEntity[] GetEntities() => Array.Empty<ConnectionEntity>();

    public string GetName() => nameof(PasswordGeneratorConnection);

    public string GetNamespace() => typeof(PasswordGeneratorConnection).Namespace ?? "IVYPasswordGenerator.Connections";
}



